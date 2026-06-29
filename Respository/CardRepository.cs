using CardProject.Models;
using CardProject.Module;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Metadata;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Net;

namespace CardProject.Respository
{
    public class CardRepository
    {
        private readonly IConfiguration _configuration;

        public CardRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new SqlConnection(connectionString);
        }

        public async Task<UserModel> RegisterAsync(UserModel user)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@FirstName", user.FirstName);
                    parameters.Add("@LastName", user.LastName);
                    parameters.Add("@Email", user.Email);
                    parameters.Add("@Password", user.Password);
                    parameters.Add("@PhoneNumber", user.PhoneNumber);
                    parameters.Add("@Address", user.Address);
                   

                    var result = await connection.QueryFirstOrDefaultAsync<UserModel>("RegisterMember",parameters,commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RegisterAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<UserModel> LoginAsync(UserModel user)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Email", user.Email);
                    parameters.Add("@Password", user.Password);
                                    
                    var result = await connection.QueryFirstOrDefaultAsync<UserModel>("LoginUser", parameters, commandType: CommandType.StoredProcedure);                  
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoginAsync: {ex.Message}");
                throw;
            }
        }
	
		public async Task<UserModel> AddUserAsync(UserModel user, int chitId)
		{
			try
			{
				using (var connection = GetConnection())
				{
					await connection.OpenAsync();
					var parameters = new DynamicParameters();
					parameters.Add("@FirstName", user.FirstName);
					parameters.Add("@LastName", user.LastName);
					parameters.Add("@Email", user.Email);
					parameters.Add("@Password", user.Password);
					parameters.Add("@PhoneNumber", user.PhoneNumber);
					parameters.Add("@Address", user.Address);
					parameters.Add("@ChitId", chitId);
                    parameters.Add("@ImagePath", user.ImagePath);

                    var result = await connection.QueryFirstOrDefaultAsync<UserModel>("AddUser", parameters, commandType: CommandType.StoredProcedure);
					return result;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error in AddUserAsync: {ex.Message}");
				throw;
			}
		}
        public async Task<string> GetForgeAccessToken()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://developer.api.autodesk.com/authentication/v2/token");

            var keyValues = new Dictionary<string, string>
            {
              {"client_id", "cI4GdckrhYk8qY1EWLalHW8AHIGIXttwAe1QeFaCOBrliC5W"},
               {"client_secret", "i9TIQ2egHTL6hsGQC8fJX2o69AGOIcGzxfKjCikgnwfSGUSc8UTlAmuYd3bckVUq"},
               {"grant_type", "client_credentials"},
               {"scope", "data:read data:write data:create bucket:create bucket:read"}
             };

            request.Content = new FormUrlEncodedContent(keyValues);
            var response = await client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Response Content: " + content); // Log response content

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new Exception("Authentication failed. Check your credentials and permissions.");
            }
            var json = JsonDocument.Parse(content);
            return json.RootElement.GetProperty("access_token").GetString();
        }

        public async Task<string> UploadToForge(string accessToken, IFormFile file)
        {
            var bucketKey = "myapp-bucket-20240506";
            var objectName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            var (uploadKey, urls) = await GetSignedUrls(accessToken, bucketKey, objectName, file.Length);

            await UploadToS3(file, urls);

            return await CompleteUpload(accessToken, bucketKey, objectName, uploadKey);
        }

        private async Task<(string uploadKey, List<string> urls)> GetSignedUrls(
            string accessToken, string bucketKey, string objectName, long fileSize)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var partSize = 5 * 1024 * 1024; 
            var partCount = (int)Math.Ceiling(fileSize / (double)partSize);

            var response = await client.GetAsync(
                $"https://developer.api.autodesk.com/oss/v2/buckets/{bucketKey}/objects/{objectName}/signeds3upload?parts={partCount}");

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return (
                json.GetProperty("uploadKey").GetString(),
                json.GetProperty("urls").EnumerateArray().Select(u => u.GetString()).ToList()
            );
        }

        private async Task UploadToS3(IFormFile file, List<string> signedUrls)
        {
            using var stream = file.OpenReadStream();
            var buffer = new byte[5 * 1024 * 1024]; // 5MB chunks

            for (int i = 0; i < signedUrls.Count; i++)
            {
                var bytesRead = await stream.ReadAsync(buffer);
                using var content = new ByteArrayContent(buffer, 0, bytesRead);
                await new HttpClient().PutAsync(signedUrls[i], content);
            }
        }

        private async Task<string> CompleteUpload(
            string accessToken, string bucketKey, string objectName, string uploadKey)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.PostAsync(
                $"https://developer.api.autodesk.com/oss/v2/buckets/{bucketKey}/objects/{objectName}/signeds3upload",
                new StringContent(JsonSerializer.Serialize(new { uploadKey }), Encoding.UTF8, "application/json"));

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("objectId").GetString();

        }


        public async Task CreateForgeBucket(string accessToken, string bucketKey)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var payload = new
            {
                bucketKey = bucketKey,
                policyKey = "transient" 
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://developer.api.autodesk.com/oss/v2/buckets", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Bucket creation failed: {response.StatusCode} - {error}");
            }
        }

        public async Task<string> TranslateToViewable(string accessToken, string objectId)
        {
            var urn = Convert.ToBase64String(Encoding.UTF8.GetBytes(objectId)).TrimEnd('=');

            var payload = new
            {
                input = new { urn },
                output = new { formats = new[] { new { type = "svf", views = new[] { "2d", "3d" } } } }
            };

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var jsonPayload = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://developer.api.autodesk.com/modelderivative/v2/designdata/job", jsonPayload);

            return urn;
        }

        public async Task<ResetPasswordModel> ResetPasswordAsync(string email,ResetPasswordModel user)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Email", email);
                    parameters.Add("@NewPassword", user.NewPassword);               
                    
                    var result = await connection.QueryFirstOrDefaultAsync<ResetPasswordModel>("ResetPassword", parameters, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ResetPasswordAsync: {ex.Message}");
                throw;
            }
        }
      
        public byte[] GeneratePdf(IEnumerable<UserModel> users)
        {
            using (var ms = new MemoryStream())
            {
                var document = new iTextSharp.text.Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(document, ms);
                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "asset", "chitlogo.png");

                if (File.Exists(logoPath))
                {
                    var logo = Image.GetInstance(logoPath);
                    logo.ScaleToFit(50f, 50f); 
                    logo.Alignment = Image.ALIGN_LEFT;
                    document.Add(logo);
                }
                
                Paragraph title = new Paragraph("User List", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);
                //document.Add(new Paragraph("User List", titleFont));
                document.Add(new Chunk("\n"));

             
                PdfPTable table = new PdfPTable(7)
                {
                    WidthPercentage = 100
                };
                table.SetWidths(new float[] { 1, 2, 2, 3, 2, 3, 4 });

               
                table.AddCell(new PdfPCell(new Phrase("ID", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("First Name", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Last Name", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Email", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Phone", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Address", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("ImagePath", headerFont)));
                



                foreach (var user in users)
                {
                    table.AddCell(new PdfPCell(new Phrase(user.ID.ToString(), bodyFont)));
                    table.AddCell(new PdfPCell(new Phrase(user.FirstName ?? "", bodyFont)));
                    table.AddCell(new PdfPCell(new Phrase(user.LastName ?? "", bodyFont)));
                    table.AddCell(new PdfPCell(new Phrase(user.Email ?? "", bodyFont)));
                    table.AddCell(new PdfPCell(new Phrase(user.PhoneNumber ?? "", bodyFont)));
                    table.AddCell(new PdfPCell(new Phrase(user.Address ?? "", bodyFont)));
                    table.AddCell(new PdfPCell(new Phrase(user.ImagePath ?? "", bodyFont)));
                }

                document.Add(table);
                document.Close();

                return ms.ToArray();
            }
        }

        public async Task<(IEnumerable<UserModel> Users, int TotalCount)> ViewAllUserAsync(int pageSize, int pageNumber, string sortDirection = "ASC", string searchKey = "")
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@PageSize", pageSize);
                parameters.Add("@PageNumber", pageNumber);
                parameters.Add("@SortDirection", sortDirection);
                parameters.Add("@SearchKey", searchKey);

                using (var multi = await connection.QueryMultipleAsync("ViewAllUser", parameters, commandType: CommandType.StoredProcedure))
                {
                    var totalCount = await multi.ReadFirstAsync<int>();
                    var users = await multi.ReadAsync<UserModel>();
                    return (users, totalCount);
                }
            }
        }


        public async Task<UserModel> GetUserByIdAsync(int id)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var result = await connection.QueryFirstOrDefaultAsync<UserModel>("GetUserById", new { UserId = id }, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUserByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<UpdateModel> UpdateUserAsync(UpdateModel user)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ID", user.ID);
                    parameters.Add("@FirstName", user.FirstName);
                    parameters.Add("@LastName", user.LastName);
                    parameters.Add("@Email", user.Email);   
                    parameters.Add("@PhoneNumber", user.PhoneNumber);
                    parameters.Add("@Address", user.Address);

                    var result = await connection.QueryFirstOrDefaultAsync<UpdateModel>("UpdateMember", parameters, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateUserAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ID", id);

                    await connection.ExecuteAsync("DeleteMember", parameters, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteUserAsync: {ex.Message}");
                throw;
            }
        }

    }
}


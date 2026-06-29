using CardProject.Models;
using Dapper;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace CardProject.Module
{
    public class HelperClass
    {
        private readonly IConfiguration _configuration;

        public HelperClass(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new SqlConnection(connectionString);
        }

        public async Task<UserModel> IsEmailExists(string email)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Email", email);

                    var result = await connection.QueryFirstOrDefaultAsync<UserModel>("IsUserEmailExists", parameters, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {            
                Console.WriteLine($"Error in IsEmailExists: {ex.Message}");
                throw;
            }
        }
    }
}

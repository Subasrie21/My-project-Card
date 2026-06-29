using CardProject.Models;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace CardProject.Respository
{
    public class FeedbackRepository
    {
        private readonly IConfiguration _configuration;

        public FeedbackRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new SqlConnection(connectionString);
        }

        public async Task<FeedbackModel> InsertFeedback(FeedbackModel feedback)
        {
            var param = new DynamicParameters();
            param.Add("@Mode", "Insert");
            param.Add("@Id", 0);
            param.Add("@Name", feedback.Name);
            param.Add("@Email", feedback.Email);
            param.Add("@Message", feedback.Message);
            param.Add("@Rating", feedback.Rating);

            try
            {
                using (var connection = GetConnection())
                {
                    var result = await connection.QueryFirstOrDefaultAsync<FeedbackModel>(
                        "usp_FeedbackDetails",
                        param,
                        commandType: CommandType.StoredProcedure
                    );
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in InsertFeedback: {ex.Message}");
                throw;
            }
        }

        public IList<FeedbackModel> GetAllFeedback()
        {
            var feedbackList = new List<FeedbackModel>();
            var param = new DynamicParameters();
            param.Add("@Mode", "GetAll");
            param.Add("@Id", 0);
            param.Add("@Name", null);
            param.Add("@Email", null);
            param.Add("@Message", null);
            param.Add("@Rating", 0);

            try
            {
                using (var connection = GetConnection())
                {
                    var result = connection.QueryAsync<FeedbackModel>(
                        "usp_FeedbackDetails",
                        param,
                        commandType: CommandType.StoredProcedure
                    ).Result;
                    feedbackList = result.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllFeedback: {ex.Message}");
            }

            return feedbackList;
        }
    }
}

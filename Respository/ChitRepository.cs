using CardProject.Models;
using CardProject.Module;
using CardProject.Respository;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace CardProject.Respository
{
    public class ChitRepository
    {
        private readonly IConfiguration _configuration;

        public ChitRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private SqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new SqlConnection(connectionString);
        }    
        public async Task <ChitModel> InsertUpdatechit(ChitModel chit)
        {
            var param = new DynamicParameters();
            if (chit != null && chit.Id > 0)
            {
                param.Add("@Mode", "Update");
                param.Add("@Id", chit.Id);
                param.Add("@UserId", chit.UserId);
                param.Add("@ChitName", chit.ChitName);
                param.Add("@ChitAmount", chit.ChitAmount);
                param.Add("@BidDate", chit.BidDate);
                param.Add("@ChitStartDate", chit.ChitStartDate);
                param.Add("@ChitEndDate", chit.ChitEndDate);
                param.Add("@NofMember", chit.NofMember);
                param.Add("@NumberOfMonth", chit.NumberOfMonth);
                param.Add("@CompanyChit", chit.CompanyChit);
                try
                {
                    using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    {
                        var result = await connection.QueryFirstOrDefaultAsync<ChitModel>("usp_ChitDetails", param, commandType: CommandType.StoredProcedure);
                        return result;
                    }
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in InsertUpdatechit: {ex.Message}");
                    throw;
                }
            }
            else
            {
                param.Add("@Mode", "Insert");
                param.Add("@Id", chit.Id);
                param.Add("@UserId", chit.UserId);
                param.Add("@ChitName", chit.ChitName);
                param.Add("@ChitAmount", chit.ChitAmount);
                param.Add("@BidDate", chit.BidDate);
                param.Add("@ChitStartDate", chit.ChitStartDate);
                param.Add("@ChitEndDate", chit.ChitEndDate);
                param.Add("@NofMember", chit.NofMember);
                param.Add("@NumberOfMonth", chit.NumberOfMonth);
                param.Add("@CompanyChit", chit.CompanyChit);
                try
                {                  
                    using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    {    
                        var result = await connection.QueryFirstOrDefaultAsync<ChitModel>("usp_ChitDetails", param, commandType: CommandType.StoredProcedure);            
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in InsertUpdatechit: {ex.Message}");
                    throw;
                }
            }
        }
	

		public IList<ChitModel> ViewAllChitAsync()
		{
			var chitdetailsData = new List<ChitModel>();
			var param = new DynamicParameters();
			param.Add("@Mode", "GetAllChit");
			param.Add("@Id", 0);
			param.Add("@UserId", 0);
			param.Add("@ChitName", null);
			param.Add("@ChitAmount", null);
			param.Add("@BidDate", null);
			param.Add("@ChitStartDate", null);
			param.Add("@ChitEndDate", null);
			param.Add("@NofMember", 0);
			param.Add("@NumberOfMonth", 0);
			param.Add("@CompanyChit", 0);

			try
			{
				using (var db = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
				{
					var mpresult = db.QueryAsync<ChitModel>("usp_ChitDetails", param, commandType: CommandType.StoredProcedure).Result;
					chitdetailsData = mpresult.ToList();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error in ViewAllDataAsync: {ex.Message}");
			}

			return chitdetailsData;
		}

		
    }
}




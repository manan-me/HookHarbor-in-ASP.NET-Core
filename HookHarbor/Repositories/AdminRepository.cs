using System.Data;
using Dapper;
using HookHarbor.Areas.Admin.Models;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly string _connectionString;

        public AdminRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is missing.");
        }

        public async Task<AdminSummaryViewModel> GetSummaryAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstAsync<AdminSummaryViewModel>(
                "sp_AdminSummary", commandType: CommandType.StoredProcedure);
        }
    }
}
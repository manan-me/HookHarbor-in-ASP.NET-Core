using Dapper;
using HookHarbor.Models;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
public class ApiKeyRepository : GenericRepository<ApiKey>, IApiKeyRepository
    {




    public ApiKeyRepository(IConfiguration configuration) : base(configuration, "ApiKeys")
        {
        }


    public async Task<ApiKey?> GetByHashAsync(string hash)
        {

            using var connection = new SqlConnection(_connectionString);
            string query = "Select * from ApiKeys where IsRevoked =0 and KeyHash=@hash";
            return await connection.QueryFirstOrDefaultAsync<ApiKey>(query, new { hash});

        }

        public async Task<IEnumerable<ApiKey>> GetByProjectAsync(int projectId, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Select a.* from ApiKeys a INNER JOIN Projects p ON p.Id=a.ProjectId where p.Id=@ProjectId and p.UserId=@userId order by a.CreatedAt DESC ";
            return await connection.QueryAsync<ApiKey>(query, new {ProjectId=projectId,userId});

        }

        public async Task<bool> RevokeAsync(int id, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Update a  set a.IsRevoked=1 from ApiKeys a INNER JOIN Projects p on p.id=a.ProjectId Where a.Id=@Id and p.UserId=@UserId";
            int result = await connection.ExecuteAsync(query, new { Id = id, UserId = userId});
            return result > 0;

        }
    }
}

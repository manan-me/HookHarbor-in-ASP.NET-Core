using Dapper;
using HookHarbor.Models;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
    public class WebEndpointRepository : GenericRepository<WebEndpoint>, IWebEndpointRepository

        
    {

        public WebEndpointRepository(IConfiguration configuration) : base(configuration, "Endpoints")
        {
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                string deleteDeliveries = @"Delete d from Deliveries d
            INNER JOIN Endpoints e on e.Id = d.EndpointId
            INNER JOIN Projects p on p.Id = e.ProjectId
            Where e.Id=@Id and p.UserId=@UserId";
                await connection.ExecuteAsync(deleteDeliveries, new { Id = id, UserId = userId }, transaction);

                string deleteEndpoint = "Delete e from Endpoints e INNER JOIN Projects p on p.id=e.ProjectId Where e.Id=@Id and p.UserId=@UserId";
                int result = await connection.ExecuteAsync(deleteEndpoint, new { Id = id, UserId = userId }, transaction);

                transaction.Commit();
                return result > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<WebEndpoint?> GetByIdAsync(int id, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Select e.* from Endpoints e INNER JOIN Projects p on p.id=e.ProjectId Where e.Id=@Id and p.UserId=@UserId";
            return await connection.QueryFirstOrDefaultAsync<WebEndpoint>(query, new { Id = id, UserId = userId });
        }

        public async Task<IEnumerable<WebEndpoint>> GetByProjectAsync(int projectId, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Select e.* from Endpoints e INNER JOIN Projects p on p.id=e.ProjectId Where e.ProjectId=@projectId and p.UserId=@UserId ORDER BY e.CreatedAt DESC";
            return await connection.QueryAsync<WebEndpoint>(query, new {  projectId, UserId = userId });
        }
        public async Task<bool> SetEnabledAsync(int id, bool isEnabled, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Update e  set e.IsEnabled=@IsEnabled from Endpoints e INNER JOIN Projects p on p.id=e.ProjectId Where e.Id=@Id and p.UserId=@UserId";
            int result = await connection.ExecuteAsync(query, new { Id = id, UserId = userId ,isEnabled=isEnabled});
            return result > 0;
        }

        public  async Task<bool> UpdateAsync(WebEndpoint endpoint, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Update e  set e.[Url] = @Url, e.EventTypes = @EventTypes from Endpoints e INNER JOIN Projects p on p.id=e.ProjectId Where e.Id=@Id and p.UserId=@UserId";
            int result = await connection.ExecuteAsync(query,new {
                endpoint.Id,
                endpoint.Url,
                endpoint.EventTypes,
                UserId = userId
            } );
            return result > 0;
        }

        public async Task<IEnumerable<WebEndpoint>> GetEnabledByProjectAsync(int projectId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Endpoints WHERE ProjectId = @ProjectId AND IsEnabled = 1";
            return await connection.QueryAsync<WebEndpoint>(query, new { ProjectId = projectId });
        }


    }
}

using HookHarbor.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository 
    {




        public ProjectRepository(IConfiguration configuration) : base(configuration, "Projects")
        {
        }





        public async Task<bool> DeleteAsync(int id, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Delete From Projects Where Id=@Id and UserId=@UserId";
            int result = await connection.ExecuteAsync(query, new { Id = id, UserId = userId });
            return result > 0;

        }

        public async Task<Project?> GetByIdAsync(int id, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Select * From Projects Where Id=@id and UserId=@UserId";
            return await connection.QueryFirstOrDefaultAsync<Project>(query, new { Id = id, UserId = userId });


        }

        public async Task<IEnumerable<Project>> GetByUserAsync(string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "Select * From Projects Where UserId=@UserId ORDER BY CreatedAt DESC";
            return await connection.QueryAsync<Project>(query, new { UserId = userId });
        }

        public new async Task<bool> UpdateAsync(Project project)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "UPDATE Projects SET Name = @Name WHERE Id = @Id AND UserId = @UserId";
            int result = await connection.ExecuteAsync(query, project);
            return result > 0;
        }
    }
}

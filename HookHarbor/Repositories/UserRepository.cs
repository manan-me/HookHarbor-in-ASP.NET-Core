using HookHarbor.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }



        public async Task<int> CreateAsync(User user)
        {
           using var connection=new SqlConnection(_connectionString);
            string query = "INSERT INTO Users (UserName,Email,PasswordHash,Role) OUTPUT INSERTED.Id VALUES (@UserName,@Email,@PasswordHash,@Role)";
            return await connection.ExecuteScalarAsync<int>(query,user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
           using var connection=new SqlConnection(_connectionString);
            string query = "Delete From Users where Id=@Id";
            int rowsAffected= await connection.ExecuteAsync(query, new {Id=id}); 
            return rowsAffected > 0;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
           using var connection=new SqlConnection(_connectionString);
            string query = "Select * from Users";
            return await connection.QueryAsync<User>(query);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            string query= "Select * from Users where Email=@Email";
            return await connection.QuerySingleOrDefaultAsync<User>(query,new {Email=email});

        }

        public async Task<User?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "select * from Users where Id=@Id";
            return await connection.QuerySingleOrDefaultAsync<User>(query, new { Id = id });
        }

        public async Task<bool> UpdateAsync(User user)
        {
            using var connection=new SqlConnection(_connectionString);
            string query = "Update Users Set UserName=@UserName,Email=@Email,Role=@Role,IsActive=@IsActive where Id=@Id";
            int rowsAffected = await connection.ExecuteAsync(query, user);
            return rowsAffected>0;
        }
    }
    
}

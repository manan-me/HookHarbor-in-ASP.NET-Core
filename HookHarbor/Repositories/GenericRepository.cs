using Microsoft.Data.SqlClient;
using Dapper;

namespace HookHarbor.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly string _connectionString;
        protected readonly string _tableName;

        public GenericRepository(IConfiguration configuration, string tableName)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is missing.");
            _tableName = tableName;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "Select * From " + _tableName;
            return await conn.QueryAsync<T>(query);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "Select * From " + _tableName + " Where Id=@Id";
            return await conn.QueryFirstOrDefaultAsync<T>(query, new { Id = id });
        }

        public async Task<int> CreateAsync(T entity)
        {
            using var conn = new SqlConnection(_connectionString);

            var names = typeof(T)
                .GetProperties()
                .Where(p => p.Name != "Id" && p.Name != "CreatedAt")
                .Select(p => p.Name)
                .ToList();

            var columns = string.Join(",", names.Select(n => $"[{n}]"));
            var parameters = string.Join(",", names.Select(n => "@" + n));
            var query = $"INSERT INTO {_tableName} ({columns}) OUTPUT INSERTED.Id VALUES ({parameters})";

            return await conn.ExecuteScalarAsync<int>(query, entity);
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            using var conn = new SqlConnection(_connectionString);

            var names = typeof(T)
                .GetProperties()
                .Where(p => p.Name != "Id" && p.Name != "CreatedAt")
                .Select(p => p.Name)
                .ToList();

            var setClause = string.Join(",", names.Select(n => $"[{n}] = @{n}"));
            var query = $"UPDATE {_tableName} SET {setClause} WHERE Id = @Id";

            int rows = await conn.ExecuteAsync(query, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "Delete From " + _tableName + " Where Id=@Id";
            int result = await conn.ExecuteAsync(query, new { Id = id });
            return result > 0;
        }
    }
}
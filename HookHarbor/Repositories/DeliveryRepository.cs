using Dapper;
using Microsoft.Data.SqlClient;
using HookHarbor.Models;

namespace HookHarbor.Repositories
{
    public class DeliveryRepository : IDeliveryRepository
    {
        private readonly string _connectionString;

        public DeliveryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<IEnumerable<DueDeliveryDto>> GetDueDeliveriesAsync(int limit = 10)
        {
            const string sql = @"
                SELECT TOP (@Limit)
                    d.Id AS DeliveryId,
                    d.EventId,
                    d.EndpointId,
                    d.AttemptCount,
                    e.Payload,
                    ep.Url,
                    ep.SigningSecret
                FROM Deliveries d
                INNER JOIN Events e ON e.Id = d.EventId
                INNER JOIN Endpoints ep ON ep.Id = d.EndpointId
                WHERE d.Status = 'Pending'
                  AND ep.IsEnabled = 1
                  AND (d.NextRetryAt IS NULL OR d.NextRetryAt <= GETUTCDATE())
                ORDER BY d.CreatedAt ASC;";

            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<DueDeliveryDto>(sql, new { Limit = limit });
        }

        public async Task RecordAttemptAsync(
            DeliveryAttempt attempt,
            string newStatus,
            int newAttemptCount,
            DateTime? nextRetryAt)
        {
            const string insertAttemptSql = @"
                INSERT INTO DeliveryAttempts
                    (DeliveryId, StatusCode, ResponseBody, LatencyMs, ErrorMessage, AttemptedAt)
                VALUES
                    (@DeliveryId, @StatusCode, @ResponseBody, @LatencyMs, @ErrorMessage, @AttemptedAt);";

            const string updateDeliverySql = @"
                UPDATE Deliveries
                SET Status = @Status,
                    AttemptCount = @AttemptCount,
                    NextRetryAt = @NextRetryAt
                WHERE Id = @DeliveryId;";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(insertAttemptSql, attempt, transaction);

                await connection.ExecuteAsync(updateDeliverySql, new
                {
                    Status = newStatus,
                    AttemptCount = newAttemptCount,
                    NextRetryAt = nextRetryAt,
                    DeliveryId = attempt.DeliveryId
                }, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<FailedDeliveryDto>> GetFailedByUserAsync(string userId)
        {
            const string sql = @"
                SELECT
                    d.Id AS DeliveryId,
                    e.EventType,
                    ep.Url AS EndpointUrl,
                    d.AttemptCount,
                    la.StatusCode AS LastStatusCode,
                    la.AttemptedAt AS LastAttemptAt
                FROM Deliveries d
                INNER JOIN Events e ON e.Id = d.EventId
                INNER JOIN Endpoints ep ON ep.Id = d.EndpointId
                INNER JOIN Projects p ON p.Id = ep.ProjectId
                OUTER APPLY (
                    SELECT TOP 1 a.StatusCode, a.AttemptedAt
                    FROM DeliveryAttempts a
                    WHERE a.DeliveryId = d.Id
                    ORDER BY a.AttemptedAt DESC
                ) la
                WHERE d.Status = 'Failed'
                  AND p.UserId = @UserId
                ORDER BY la.AttemptedAt DESC, d.Id DESC;";

            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<FailedDeliveryDto>(sql, new { UserId = userId });
        }

        public async Task<bool> ReplayFailedAsync(int deliveryId, string userId)
        {
            const string sql = @"
                UPDATE d
                SET d.Status = 'Pending',
                    d.AttemptCount = 0,
                    d.NextRetryAt = NULL
                FROM Deliveries d
                INNER JOIN Endpoints ep ON ep.Id = d.EndpointId
                INNER JOIN Projects p ON p.Id = ep.ProjectId
                WHERE d.Id = @Id
                  AND d.Status = 'Failed'
                  AND p.UserId = @UserId;";

            using var connection = new SqlConnection(_connectionString);
            int rowsAffected = await connection.ExecuteAsync(sql, new { Id = deliveryId, UserId = userId });
            return rowsAffected > 0;
        }

        public async Task<PagedResult<DeliveryLogRow>> GetLogsAsync(string userId, DeliveryLogFilter filter)
        {
            const string fromClause = @"
                FROM Deliveries d
                INNER JOIN Events e ON e.Id = d.EventId
                INNER JOIN Endpoints ep ON ep.Id = d.EndpointId
                INNER JOIN Projects p ON p.Id = ep.ProjectId";

            const string whereClause = @"
                WHERE p.UserId = @UserId
                  AND (@Status IS NULL OR d.Status = @Status)
                  AND (@EndpointId IS NULL OR d.EndpointId = @EndpointId)
                  AND (@From IS NULL OR d.CreatedAt >= @From)
                  AND (@To IS NULL OR d.CreatedAt < @To)
                  AND (@Search IS NULL
                       OR e.EventType LIKE @Search
                       OR ep.Url LIKE @Search
                       OR e.IdempotencyKey LIKE @Search)";

            string countSql = $"SELECT COUNT(*) {fromClause} {whereClause};";

            string dataSql = $@"
                SELECT
                    d.Id AS DeliveryId,
                    e.EventType,
                    ep.Url AS EndpointUrl,
                    d.Status,
                    d.AttemptCount,
                    la.StatusCode AS LastStatusCode,
                    la.LatencyMs AS LastLatencyMs,
                    d.CreatedAt
                {fromClause}
                OUTER APPLY (
                    SELECT TOP 1 a.StatusCode, a.LatencyMs
                    FROM DeliveryAttempts a
                    WHERE a.DeliveryId = d.Id
                    ORDER BY a.AttemptedAt DESC
                ) la
                {whereClause}
                ORDER BY d.CreatedAt DESC
                OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;";

            // Make "To" date inclusive of the full day by using next day midnight (< @To)
            DateTime? toExclusive = filter.To?.Date.AddDays(1);

            var parameters = new
            {
                UserId = userId,
                Status = string.IsNullOrWhiteSpace(filter.Status) ? null : filter.Status.Trim(),
                EndpointId = filter.EndpointId,
                From = filter.From?.Date,
                To = toExclusive,
                Search = string.IsNullOrWhiteSpace(filter.Search) ? null : $"%{filter.Search.Trim()}%",
                Skip = (filter.Page - 1) * filter.PageSize,
                PageSize = filter.PageSize
            };

            using var connection = new SqlConnection(_connectionString);
            int totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
            var items = (await connection.QueryAsync<DeliveryLogRow>(dataSql, parameters)).ToList();

            return new PagedResult<DeliveryLogRow>
            {
                Items = items,
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<DeliveryLogDetails?> GetDetailsAsync(string userId, int deliveryId)
        {
            const string sql = @"
                SELECT
                    d.Id AS DeliveryId,
                    e.EventType,
                    e.IdempotencyKey,
                    ep.Url AS EndpointUrl,
                    d.Status,
                    d.AttemptCount,
                    d.NextRetryAt,
                    d.CreatedAt,
                    e.Payload
                FROM Deliveries d
                INNER JOIN Events e ON e.Id = d.EventId
                INNER JOIN Endpoints ep ON ep.Id = d.EndpointId
                INNER JOIN Projects p ON p.Id = ep.ProjectId
                WHERE d.Id = @DeliveryId
                  AND p.UserId = @UserId;";

            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<DeliveryLogDetails>(
                sql, new { DeliveryId = deliveryId, UserId = userId });
        }

        public async Task<List<DeliveryAttempt>> GetAttemptsAsync(int deliveryId)
        {
            const string sql = @"
                SELECT Id, DeliveryId, StatusCode, ResponseBody, LatencyMs, ErrorMessage, AttemptedAt
                FROM DeliveryAttempts
                WHERE DeliveryId = @DeliveryId
                ORDER BY AttemptedAt ASC;";

            using var connection = new SqlConnection(_connectionString);
            return (await connection.QueryAsync<DeliveryAttempt>(sql, new { DeliveryId = deliveryId })).ToList();
        }

        public async Task<List<EndpointOptionDto>> GetUserEndpointsAsync(string userId)
        {
            const string sql = @"
                SELECT ep.Id, ep.Url
                FROM Endpoints ep
                INNER JOIN Projects p ON p.Id = ep.ProjectId
                WHERE p.UserId = @UserId
                ORDER BY ep.Url ASC;";

            using var connection = new SqlConnection(_connectionString);
            return (await connection.QueryAsync<EndpointOptionDto>(sql, new { UserId = userId })).ToList();
        }
    }
}

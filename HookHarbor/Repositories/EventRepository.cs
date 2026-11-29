using Dapper;
using HookHarbor.Models;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
    public class EventRepository : GenericRepository<WebhookEvent>, IEventRepository
    {
        public EventRepository(IConfiguration configuration) : base(configuration, "Events")
        {
        }

        public async Task<WebhookEvent?> GetByIdempotencyKeyAsync(int projectId, string key)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Events WHERE ProjectId = @ProjectId AND IdempotencyKey = @Key";
            return await connection.QueryFirstOrDefaultAsync<WebhookEvent>(query, new { ProjectId = projectId, Key = key });
        }

        public async Task<int> CreateWithDeliveriesAsync(WebhookEvent evt, List<int> endpointIds)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                string eventQuery = @"
                    INSERT INTO Events (ProjectId, EventType, Payload, IdempotencyKey)
                    OUTPUT INSERTED.Id
                    VALUES (@ProjectId, @EventType, @Payload, @IdempotencyKey)";

                int eventId = await connection.ExecuteScalarAsync<int>(eventQuery, evt, transaction);

                string deliveryQuery = @"
                    INSERT INTO Deliveries (EventId, EndpointId, NextRetryAt)
                    VALUES (@EventId, @EndpointId, GETUTCDATE())";

                foreach (int endpointId in endpointIds)
                {
                    await connection.ExecuteAsync(deliveryQuery, new { EventId = eventId, EndpointId = endpointId }, transaction);
                }

                transaction.Commit();
                return eventId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
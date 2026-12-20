using System.Data;
using Dapper;
using HookHarbor.Models;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly string _connectionString;

        public DashboardRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<DashboardViewModel> GetDashboardAsync(string userId)
        {
            Console.WriteLine("DB hit");
            using var connection = new SqlConnection(_connectionString);

            var summary = await connection.QueryFirstOrDefaultAsync<SummaryRow>(
                "sp_DashboardSummary",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure);

            var volumeRows = await connection.QueryAsync<DailyVolume>(
                "sp_EventVolumeByDay",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure);

            int delivered = summary?.Delivered ?? 0;
            int failed = summary?.Failed ?? 0;
            int completed = delivered + failed;

            // Division guard: null when no finished deliveries exist
            double? successRate = completed > 0
                ? Math.Round((double)delivered / completed * 100, 1)
                : null;

            // Fill missing days with 0 so chart always shows exactly 7 bars
            var volumeLookup = volumeRows.ToDictionary(r => r.Date.Date, r => r.Count);
            var startDate = DateTime.UtcNow.Date.AddDays(-6);
            var filledVolume = new List<DailyVolume>();

            for (int i = 0; i < 7; i++)
            {
                var date = startDate.AddDays(i);
                filledVolume.Add(new DailyVolume
                {
                    Date = date,
                    Count = volumeLookup.TryGetValue(date, out var count) ? count : 0
                });
            }

            return new DashboardViewModel
            {
                TotalEvents = summary?.TotalEvents ?? 0,
                Delivered = delivered,
                Failed = failed,
                Pending = summary?.Pending ?? 0,
                SuccessRate = successRate,
                AvgLatencyMs = summary?.AvgLatencyMs.HasValue == true
                    ? Math.Round(summary.AvgLatencyMs.Value, 1)
                    : null,
                DailyVolume = filledVolume
            };
        }

        private class SummaryRow
        {
            public int TotalEvents { get; set; }
            public int Delivered { get; set; }
            public int Failed { get; set; }
            public int Pending { get; set; }
            public double? AvgLatencyMs { get; set; }
        }
    }
}

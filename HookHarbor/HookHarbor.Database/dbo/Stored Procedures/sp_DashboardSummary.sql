CREATE   PROCEDURE sp_DashboardSummary
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (
            SELECT COUNT(*)
            FROM Events e
            INNER JOIN Projects p ON p.Id = e.ProjectId
            WHERE p.UserId = @UserId
        ) AS TotalEvents,
        COUNT(CASE WHEN d.Status = 'Delivered' THEN 1 END) AS Delivered,
        COUNT(CASE WHEN d.Status = 'Failed' THEN 1 END) AS Failed,
        COUNT(CASE WHEN d.Status = 'Pending' THEN 1 END) AS Pending,
        (
            SELECT AVG(CAST(a.LatencyMs AS FLOAT))
            FROM DeliveryAttempts a
            INNER JOIN Deliveries d2 ON d2.Id = a.DeliveryId
            INNER JOIN Endpoints ep2 ON ep2.Id = d2.EndpointId
            INNER JOIN Projects p2 ON p2.Id = ep2.ProjectId
            WHERE p2.UserId = @UserId
              AND a.StatusCode >= 200
              AND a.StatusCode < 300
        ) AS AvgLatencyMs
    FROM Deliveries d
    INNER JOIN Endpoints ep ON ep.Id = d.EndpointId
    INNER JOIN Projects p ON p.Id = ep.ProjectId
    WHERE p.UserId = @UserId;
END;

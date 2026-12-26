CREATE PROCEDURE sp_AdminSummary
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*) FROM AspNetUsers) AS TotalUsers,
        (SELECT COUNT(*) FROM Projects) AS TotalProjects,
        (SELECT COUNT(*) FROM Endpoints) AS TotalEndpoints,
        (SELECT COUNT(*) FROM Events) AS TotalEvents,
        (SELECT COUNT(*) FROM Deliveries WHERE Status = 'Pending') AS PendingDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE Status = 'Delivered') AS DeliveredDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE Status = 'Failed') AS FailedDeliveries;
END

CREATE   PROCEDURE sp_EventVolumeByDay
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(e.CreatedAt AS DATE) AS [Date],
        COUNT(*) AS [Count]
    FROM Events e
    INNER JOIN Projects p ON p.Id = e.ProjectId
    WHERE p.UserId = @UserId
      AND e.CreatedAt >= CAST(DATEADD(DAY, -6, GETUTCDATE()) AS DATE)
    GROUP BY CAST(e.CreatedAt AS DATE)
    ORDER BY [Date] ASC;
END;

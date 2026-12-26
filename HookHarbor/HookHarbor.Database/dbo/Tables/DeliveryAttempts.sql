CREATE TABLE [dbo].[DeliveryAttempts] (
    [Id]           INT             IDENTITY (1, 1) NOT NULL,
    [DeliveryId]   INT             NOT NULL,
    [StatusCode]   INT             NULL,
    [ResponseBody] NVARCHAR (2000) NULL,
    [LatencyMs]    INT             NOT NULL,
    [ErrorMessage] NVARCHAR (500)  NULL,
    [AttemptedAt]  DATETIME2 (7)   DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DeliveryAttempts_Deliveries] FOREIGN KEY ([DeliveryId]) REFERENCES [dbo].[Deliveries] ([Id]) ON DELETE CASCADE
);


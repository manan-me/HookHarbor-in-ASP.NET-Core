CREATE TABLE [dbo].[Deliveries] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [EventId]      INT           NOT NULL,
    [EndpointId]   INT           NOT NULL,
    [Status]       NVARCHAR (20) DEFAULT ('Pending') NOT NULL,
    [AttemptCount] INT           DEFAULT ((0)) NOT NULL,
    [NextRetryAt]  DATETIME2 (7) NULL,
    [CreatedAt]    DATETIME2 (7) DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Deliveries_Endpoints] FOREIGN KEY ([EndpointId]) REFERENCES [dbo].[Endpoints] ([Id]),
    CONSTRAINT [FK_Deliveries_Events] FOREIGN KEY ([EventId]) REFERENCES [dbo].[Events] ([Id]) ON DELETE CASCADE
);


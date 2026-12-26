CREATE TABLE [dbo].[Events] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [ProjectId]      INT            NOT NULL,
    [EventType]      NVARCHAR (100) NOT NULL,
    [Payload]        NVARCHAR (MAX) NOT NULL,
    [IdempotencyKey] NVARCHAR (100) NOT NULL,
    [CreatedAt]      DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Events_Projects] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE CASCADE
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Events_ProjectId_IdempotencyKey]
    ON [dbo].[Events]([ProjectId] ASC, [IdempotencyKey] ASC);


CREATE TABLE [dbo].[Endpoints] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [ProjectId]     INT            NOT NULL,
    [Url]           NVARCHAR (500) NOT NULL,
    [SigningSecret] NVARCHAR (100) NOT NULL,
    [EventTypes]    NVARCHAR (500) NOT NULL,
    [IsEnabled]     BIT            DEFAULT ((1)) NOT NULL,
    [CreatedAt]     DATETIME2 (7)  DEFAULT (sysutcdatetime()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Endpoints_Projects] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE CASCADE
);


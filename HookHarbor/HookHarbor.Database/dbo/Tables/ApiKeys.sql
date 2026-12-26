CREATE TABLE [dbo].[ApiKeys] (
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [ProjectId] INT            NOT NULL,
    [Name]      NVARCHAR (100) NOT NULL,
    [KeyPrefix] NVARCHAR (20)  NOT NULL,
    [KeyHash]   NVARCHAR (64)  NOT NULL,
    [IsRevoked] BIT            DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ApiKeys_Projects] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE CASCADE,
    UNIQUE NONCLUSTERED ([KeyHash] ASC)
);


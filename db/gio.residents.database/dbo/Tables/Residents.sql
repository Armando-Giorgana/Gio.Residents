CREATE TABLE [dbo].[Residents]
(
    [Id]     INT           IDENTITY (1, 1) NOT NULL,
    [Name]   NVARCHAR(100) NOT NULL,
    [TypeId] TINYINT       NOT NULL,
    CONSTRAINT [PK_Residents] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Residents_ResidentTypes_TypeId] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[ResidentTypes] ([Id])
)
GO

CREATE NONCLUSTERED INDEX [IX_Residents_TypeId]
    ON [dbo].[Residents] ([TypeId] ASC)
GO

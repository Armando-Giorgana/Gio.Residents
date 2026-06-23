CREATE TABLE [dbo].[ResidentTypes]
(
    [Id]   TINYINT      NOT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_ResidentTypes] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO

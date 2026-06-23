MERGE [dbo].[ResidentTypes] AS target
USING (
    VALUES
        (1, 'Home'),
        (2, 'Department')
) AS source ([Id], [Name])
ON (target.[Id] = source.[Id])
WHEN MATCHED THEN
    UPDATE SET [Name] = source.[Name]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name])
    VALUES (source.[Id], source.[Name]);

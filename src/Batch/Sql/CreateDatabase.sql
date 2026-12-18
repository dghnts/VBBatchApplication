IF DB_ID(@database) IS NULL
    BEGIN
        DECLARE @sql AS NVARCHAR (300) = N'CREATE DATABASE ' + QUOTENAME(@database);
        EXECUTE (@sql);
    END
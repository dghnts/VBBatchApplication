-- トランザクション終了まで同じハッシュへの更新を直列化する。
DECLARE @currentStatus nvarchar(32);
SELECT @currentStatus = Status
FROM dbo.ImportedFiles WITH (UPDLOCK, HOLDLOCK)
WHERE ContentHash = @hash;

IF @currentStatus = N'Imported'
BEGIN
    SELECT CAST(0 AS bit);
    RETURN;
END;

IF @currentStatus IS NULL
    INSERT INTO dbo.ImportedFiles (ContentHash, FileName, Status, Message, UpdatedUtc)
    VALUES (@hash, @name, @status, @message, SYSUTCDATETIME());
ELSE
    UPDATE dbo.ImportedFiles
    SET FileName = @name, Status = @status, Message = @message, UpdatedUtc = SYSUTCDATETIME()
    WHERE ContentHash = @hash;

SELECT CAST(1 AS bit);

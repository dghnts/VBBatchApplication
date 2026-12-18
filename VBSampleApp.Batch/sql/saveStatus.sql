UPDATE dbo.ImportedFiles WITH (UPDLOCK, SERIALIZABLE)
SET    FileName   = @name,
       Status     = @status,
       Message    = @message,
       UpdatedUtc = SYSUTCDATETIME()
WHERE  ContentHash = @hash
       AND Status <> N'Imported';

IF NOT EXISTS (SELECT 1
               FROM   dbo.ImportedFiles
               WHERE  ContentHash = @hash)
    INSERT  INTO dbo.ImportedFiles (ContentHash, FileName, Status, Message, UpdatedUtc)
    VALUES                        (@hash, @name, @status, @message, SYSUTCDATETIME());
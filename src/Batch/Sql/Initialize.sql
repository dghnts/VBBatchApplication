IF OBJECT_ID(N'dbo.Receipts', N'U') IS NULL
    CREATE TABLE dbo.Receipts (
        ReceiptId     UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        PurchaseDate  DATE             NOT NULL,
        StoreName     NVARCHAR (MAX)   NOT NULL,
        TotalAmount   BIGINT           NOT NULL,
        PaymentMethod NVARCHAR (100)   NOT NULL,
        Category      NVARCHAR (100)   NOT NULL,
        UpdatedUtc    DATETIME2 (7)    NOT NULL
    );

IF NOT EXISTS (SELECT 1
               FROM   sys.indexes
               WHERE  object_id = OBJECT_ID(N'dbo.Receipts')
                      AND name = N'IX_Receipts_PurchaseDate')
    CREATE INDEX IX_Receipts_PurchaseDate
        ON dbo.Receipts(PurchaseDate);

IF OBJECT_ID(N'dbo.ImportedFiles', N'U') IS NULL
    CREATE TABLE dbo.ImportedFiles (
        ContentHash NVARCHAR (64)  NOT NULL PRIMARY KEY,
        FileName    NVARCHAR (260) NOT NULL,
        Status      NVARCHAR (32)  NOT NULL,
        Message     NVARCHAR (MAX) NOT NULL,
        UpdatedUtc  DATETIME2 (7)  NOT NULL
    );

IF OBJECT_ID(N'dbo.ReceiptOptions', N'U') IS NULL
    CREATE TABLE dbo.ReceiptOptions (
        OptionType  NVARCHAR (50)  NOT NULL,
        OptionValue NVARCHAR (100) NOT NULL,
        SortOrder   INT            NOT NULL,
        PRIMARY KEY (OptionType, OptionValue)
    );
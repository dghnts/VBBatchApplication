UPDATE dbo.Receipts WITH (UPDLOCK, SERIALIZABLE)
SET    PurchaseDate  = @date,
       StoreName     = @store,
       TotalAmount   = @amount,
       PaymentMethod = @payment,
       Category      = @category,
       UpdatedUtc    = SYSUTCDATETIME()
WHERE  ReceiptId = @id;

IF @@ROWCOUNT = 0
    INSERT  INTO dbo.Receipts (ReceiptId, PurchaseDate, StoreName, TotalAmount, PaymentMethod, Category, UpdatedUtc)
    VALUES                   (@id, @date, @store, @amount, @payment, @category, SYSUTCDATETIME());
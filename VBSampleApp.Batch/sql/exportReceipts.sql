SELECT ReceiptId, PurchaseDate, StoreName, TotalAmount, PaymentMethod, Category
FROM dbo.Receipts
ORDER BY PurchaseDate, ReceiptId;

SELECT   CONVERT (CHAR (7), PurchaseDate, 126) AS PurchaseMonth,
         SUM(TotalAmount) AS Total
FROM     dbo.Receipts
GROUP BY CONVERT (CHAR (7), PurchaseDate, 126)
ORDER BY PurchaseMonth;
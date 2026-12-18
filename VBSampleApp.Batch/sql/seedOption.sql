-- 登録済みの選択肢や表示順は変更しない。
INSERT INTO dbo.ReceiptOptions (OptionType, OptionValue, SortOrder)
SELECT src.OptionType, src.OptionValue, src.SortOrder
FROM (VALUES
    (N'PaymentMethod', N'現金', 0),
    (N'PaymentMethod', N'クレジットカード', 1),
    (N'PaymentMethod', N'デビットカード', 2),
    (N'PaymentMethod', N'電子マネー', 3),
    (N'PaymentMethod', N'QRコード決済', 4),
    (N'PaymentMethod', N'商品券', 5),
    (N'PaymentMethod', N'その他', 6),
    (N'Category', N'食費', 0),
    (N'Category', N'日用品', 1),
    (N'Category', N'医薬品', 2),
    (N'Category', N'衣料品', 3),
    (N'Category', N'その他', 4)
) AS src(OptionType, OptionValue, SortOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.ReceiptOptions WITH (UPDLOCK, HOLDLOCK)
    WHERE OptionType = src.OptionType AND OptionValue = src.OptionValue
);

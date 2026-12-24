Partial Public MustInherit Class ReceiptReaderTestBase

    ' CSVヘッダー
    Protected Const CsvHeader As String = "レシートID,購入日,店舗名,合計金額,支払方法,費目"

    ' 基準テストデータ
    Protected Const DefaultPurchaseDateText As String = "2024-12-01"
    Protected Const DefaultStoreName As String = "東京商店"
    Protected Const DefaultTotalAmountText As String = "1200"
    Protected Const DefaultTotalAmount As Long = 1200L
    Protected Const DefaultPaymentMethod As String = "現金"
    Protected Const DefaultCategory As String = "食費"

    ' テスト用レシートID
    Protected Const TestGuid1 As String = "550e8400-e29b-41d4-a716-446655440000"
    Protected Const TestGuid2 As String = "550e8400-e29b-41d4-a716-446655440001"

    ' 一時フォルダー・ファイル
    Private Const TempDirectoryPrefix As String = "ReceiptReaderTests_"
    Private Const CsvFileName As String = "test.csv"
End Class

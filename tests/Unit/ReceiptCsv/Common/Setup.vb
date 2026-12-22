Imports System.IO

Partial Public MustInherit Class ReceiptCsvTestBase
    Protected Const CsvHeader As String = "レシートID,購入日,店舗名,合計金額,支払方法,費目"
    Protected Const DefaultPurchaseDateText As String = "2024-12-01"
    Protected Const DefaultStoreName As String = "東京商店"
    Protected Const DefaultAmount As String = "1200"
    Protected Const DefaultPaymentMethod As String = "現金"
    Protected Const DefaultCategory As String = "食費"
    Protected Const CsvDataRow As String = "," & DefaultPurchaseDateText & "," & DefaultStoreName & "," & DefaultAmount & "," & DefaultPaymentMethod & "," & DefaultCategory
    Protected Const TestGuid1 As String = "550e8400-e29b-41d4-a716-446655440000"
    Protected Const TestGuid2 As String = "550e8400-e29b-41d4-a716-446655440001"
    Private Const TempDirectoryPrefix As String = "ReceiptCsvTests_"
    Private Const CsvFileName As String = "test.csv"

    ' 一時フォルダーのパス
    Private _tempDirectoryPath As String

    ' テスト用CSVファイルのパス
    Protected _csvFilePath As String

    ' 支払方法の選択肢一覧
    Protected _paymentMethods As ISet(Of String)

    ' 費目の選択肢一覧
    Protected _categories As ISet(Of String)

    ' テスト実行情報
    Public Property TestContext As TestContext

    <TestInitialize>
    Public Sub TestInitialize()
        ' 一時フォルダーのパスを作成
        _tempDirectoryPath = Path.Combine(Path.GetTempPath(), TempDirectoryPrefix & Guid.NewGuid().ToString("N"))

        '一時ディレクトリの作成
        Directory.CreateDirectory(_tempDirectoryPath)

        ' テスト用CSVファイルのパスを設定
        _csvFilePath = Path.Combine(_tempDirectoryPath, CsvFileName)

        ' 支払方法の選択肢一覧を初期化
        _paymentMethods = New HashSet(Of String)(StringComparer.Ordinal) From {
            "現金",
            "Card"
        }
        ' 費目の選択肢一覧を初期化
        _categories = New HashSet(Of String)(StringComparer.Ordinal) From {
            "食費",
            "Food"
        }
    End Sub

    <TestCleanup>
    Public Sub TestCleanup()
        ' 一時フォルダーのパスが設定されていない場合は処理を終了
        If String.IsNullOrEmpty(_tempDirectoryPath) Then Return

        Try
            ' 一時フォルダーを削除
            Directory.Delete(_tempDirectoryPath, True)
        Catch ex As DirectoryNotFoundException
            ' 一時フォルダーが存在しない場合は無視
        Catch ex As Exception
            ' 削除失敗時の情報を記録
            TestContext.WriteLine($"テスト名：{TestContext.TestName}")
            TestContext.WriteLine($"削除対象：{_tempDirectoryPath}")
            TestContext.WriteLine($"エラー内容：{ex.Message}")

            Throw
        End Try
    End Sub

End Class

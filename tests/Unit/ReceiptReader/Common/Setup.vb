Imports System.IO

Partial Public MustInherit Class ReceiptReaderTestBase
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
        ' 並列実行でもファイルが競合しないようにテストごとに専用フォルダーを作成する
        _tempDirectoryPath = Path.Combine(Path.GetTempPath(), TempDirectoryPrefix & Guid.NewGuid().ToString("N"))
        Directory.CreateDirectory(_tempDirectoryPath)
        _csvFilePath = Path.Combine(_tempDirectoryPath, CsvFileName)

        ' 選択肢を空にするテストが他のケースに影響しないよう、毎回作り直す
        _paymentMethods = New HashSet(Of String)(StringComparer.Ordinal) From {
            DefaultPaymentMethod,
            "Card"
        }
        _categories = New HashSet(Of String)(StringComparer.Ordinal) From {
            DefaultCategory,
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

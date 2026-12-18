Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports System.IO
Imports System.Text


<TestClass>
Public Class ReceiptCsvTests
    Private Const CsvHeader As String = "レシートID,購入日,店舗名,合計金額,支払方法,費目"
    Private Const CsvDataRow As String = ",2024-12-01,東京商店,1200,現金,食費"
    Private Const TestGuid1 As String = "550e8400-e29b-41d4-a716-446655440000"
    Private Const TestGuid2 As String = "550e8400-e29b-41d4-a716-446655440001"
    Private Const TempDirectoryPrefix As String = "ReceiptCsvTests_"
    Private Const CsvFileName As String = "test.csv"

    ' 一時フォルダーのパス
    Private _tempDirectoryPath As String

    ' テスト用CSVファイルのパス
    Private _csvFilePath As String

    ' 支払方法の選択肢一覧
    Private _paymentMethods As ISet(Of String)

    ' 費目の選択肢一覧
    Private _categories As ISet(Of String)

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

    <TestMethod>
    Sub TestSub()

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

    ' テスト用CSVファイルを作成
    Private Sub CreateCsvFile(
        Optional header As String = CsvHeader,
        Optional dataRow As String = CsvDataRow,
        Optional encoding As Encoding = Nothing,
        Optional newLine As String = vbCrLf,
        Optional hasLastNewLine As Boolean = True)

        ' 文字コードの初期設定
        If encoding Is Nothing Then
            encoding = New UTF8Encoding(True)
        End If

        ' CSVの内容を作成
        Dim lines As New List(Of String)

        If header IsNot Nothing Then
            lines.Add(header)
        End If

        If dataRow IsNot Nothing Then
            lines.Add(dataRow)
        End If

        Dim csvContent As String = String.Join(newLine, lines)

        ' 最終行の改行を追加
        If hasLastNewLine AndAlso lines.Count > 0 Then
            csvContent &= newLine
        End If

        ' CSVファイルを出力
        File.WriteAllText(_csvFilePath, csvContent, encoding)

    End Sub

    ' テスト用バイナリファイルを作成
    Private Sub CreateBinaryFile(data As Byte())

        ' 指定されたバイト配列をファイルに出力
        File.WriteAllBytes(_csvFilePath, data)

    End Sub

End Class

Imports System.IO
Imports System.Text
Imports Microsoft.VisualStudio.TestTools.UnitTesting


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
    <TestCategory("File")>
    Sub F01()
        'テストデータの準備
        Me.CreateCsvFile()

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("File")>
    Sub F02()
        'テストデータの準備
        Me.CreateCsvFile(encoding:=New UTF8Encoding(False))

        '実行・検証
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)
    End Sub

    <TestMethod>
    <TestCategory("File")>
    <DataRow(932, DisplayName:="F03_ShiftJIS")>
    <DataRow(1200, DisplayName:="F04_UTF16LE")>
    Sub F03_F04(encoding_number As Integer)
        'テストデータの準備
        Me.CreateCsvFile(encoding:=Encoding.GetEncoding(encoding_number))
        '実行・検証
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)
    End Sub

    <TestMethod>
    <TestCategory("File")>
    <DataRow(New Byte() {}, "UTF-8 BOM", DisplayName:="F05_0byte")>
    <DataRow(New Byte() {&HEF}, "UTF-8 BOM", DisplayName:="F06_1byte")>
    <DataRow(New Byte() {&HEF, &HBB}, "UTF-8 BOM", DisplayName:="F06_2byte")>
    <DataRow(New Byte() {&HEF, &HBB, &HBF}, "CSVヘッダー", DisplayName:="F07_BOMOnly")>
    Sub F05_F07(data As Byte(), expectedMessage As String)
        'テストデータの準備
        Me.CreateBinaryFile(data)
        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        ' エラーメッセージの検証
        Assert.Contains(expectedMessage, ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("File")>
    Sub F08()
        'テストデータの準備
        Me.CreateCsvFile()

        ' CSVファイルをバイト配列として取得
        Dim data As Byte() = File.ReadAllBytes(_csvFilePath)

        ' 店舗名の先頭バイトの位置を取得
        Dim index As Integer =
        Encoding.UTF8.GetPreamble().Length +
        Encoding.UTF8.GetByteCount(
            CsvHeader & vbCrLf & ",2024-12-01,")

        ' 不正なUTF-8バイトに置換
        data(index) = &HFF

        ' CSVファイルを上書き
        Me.CreateBinaryFile(data)

        '実行・検証
        Assert.ThrowsExactly(Of DecoderFallbackException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)
    End Sub

    <TestMethod>
    <TestCategory("File")>
    Sub F09()
        'テストデータの準備
        'CSVファイルは作成しない

        '実行・検証
        Assert.ThrowsExactly(Of FileNotFoundException)(
        Sub()
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
        End Sub)
    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Sub H01()
        'テストデータの準備
        Me.CreateCsvFile()

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H02()

        ' テストデータの準備
        Me.CreateCsvFile(header:=Nothing)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        ' エラーメッセージの検証
        StringAssert.Contains(ex.Message, "1列目")
        StringAssert.Contains(ex.Message, "レシートID")

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法", DisplayName:="H03")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法,費目,備考", DisplayName:="H04")>
    Sub H03_H04(test_header As String)
        'テストデータの準備
        Me.CreateCsvFile(header:=test_header)

        '実行・検証
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    <DataRow("レシートIE,購入日,店舗名,合計金額,支払方法,費目",
         1, "レシートID", DisplayName:="H05_レシートID")>
    <DataRow("レシートID,購入,店舗名,合計金額,支払方法,費目",
         2, "購入日", DisplayName:="H05_購入日")>
    <DataRow("レシートID,購入日,店舗,合計金額,支払方法,費目",
         3, "店舗名", DisplayName:="H05_店舗名")>
    <DataRow("レシートID,購入日,店舗名,合計,支払方法,費目",
         4, "合計金額", DisplayName:="H05_合計金額")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払,費目",
         5, "支払方法", DisplayName:="H05_支払方法")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法,費",
         6, "費目", DisplayName:="H05_費目")>
    <DataRow("レシートID,店舗名,購入日,合計金額,支払方法,費目",
         2, "購入日", DisplayName:="H06")>
    <DataRow("レシートID,購入日, 店舗名,合計金額,支払方法,費目",
         3, "店舗名", DisplayName:="H07_before")>
    <DataRow("レシートID,購入日,店舗名 ,合計金額,支払方法,費目",
         3, "店舗名", DisplayName:="H07_after")>
    Public Sub H05(testHeader As String,
               columnNumber As Integer,
               expectedHeader As String)

        ' テストデータの準備
        Me.CreateCsvFile(header:=testHeader)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        ' エラーメッセージの検証
        StringAssert.Contains(ex.Message, $"{columnNumber}列目")
        StringAssert.Contains(ex.Message, expectedHeader)

    End Sub


    <TestMethod>
    <TestCategory("Header")>
    Public Sub H08()

        ' テストデータの準備
        Dim header As String =
        """レシートID"",""購入日"",""店舗名"",""合計金額"",""支払方法"",""費目"""

        Me.CreateCsvFile(header:=header)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H09()

        ' テストデータの準備
        Me.CreateCsvFile(header:="""" & CsvHeader)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        StringAssert.Contains(ex.Message, "CSVヘッダーの形式")

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H10()

        ' テストデータの準備
        Me.CreateCsvFile(dataRow:=Nothing)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(0, result.Records.Count)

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


    ' 基準レコードの検証
    Private Sub AssertDefaultRecord(result As ReceiptFile)

        Assert.IsNotNull(result)
        Assert.AreEqual(1, result.Records.Count)

        Dim record As ReceiptRecord = result.Records(0)

        Assert.AreEqual(String.Empty, record.ReceiptId)
        Assert.AreEqual(New DateTime(2024, 12, 1), record.PurchaseDate)
        Assert.AreEqual("東京商店", record.StoreName)
        Assert.AreEqual(1200L, record.TotalAmount)
        Assert.AreEqual("現金", record.PaymentMethod)
        Assert.AreEqual("食費", record.Category)

    End Sub

End Class

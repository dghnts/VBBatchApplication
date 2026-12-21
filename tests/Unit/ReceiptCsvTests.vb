Imports System.IO
Imports System.Resources
Imports System.Text

<TestClass>
Partial Public Class ReceiptCsvTests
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

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R01()

        ' テストデータの準備
        Me.CreateCsvFile()

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R02()

        ' テストデータの準備
        Dim row1 As String = CsvDataRow.Replace("東京商店", "店舗A")
        Dim row2 As String = CsvDataRow.Replace("東京商店", "店舗B")

        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0), "店舗A")
        AssertRecord(result.Records(1), "店舗B")

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow("", DisplayName:="R03")>
    <DataRow(" ", DisplayName:="R04")>
    Public Sub R03_R04(blankLine As String)
        'テストデータの準備
        Dim row1 As String = CsvDataRow.Replace("東京商店", "店舗A")
        Dim row2 As String = CsvDataRow.Replace("東京商店", "店舗B")

        Dim dataRows As String = row1 & vbCrLf & blankLine & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0), "店舗A")
        AssertRecord(result.Records(1), "店舗B")

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow(",食費", "", DisplayName:="R05")>
    <DataRow("食費", "食費,", DisplayName:="R06")>
    Public Sub R05_R06(original As String, replace As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(original, replace)

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
             Sub()
                 ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
             End Sub)

        'エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("列数が6列ではありません", ex.Message)
    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R07()
        'テストデータの準備
        Me.CreateCsvFile(dataRow:=",,,,,")

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        'エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("「購入日」が空欄です", ex.Message)
    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow("""東京,本店""", "東京,本店", DisplayName:="R08")>
    <DataRow("""東京""""本店""", "東京""本店", DisplayName:="R09")>
    Public Sub R08_R09(replace As String, expected As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace("東京商店", replace)

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Assert.IsNotNull(result)
        Assert.AreEqual(1, result.Records.Count)
        AssertRecord(result.Records(0), expected)

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R10()

        ' テストデータの準備
        Dim row As String =
        CsvDataRow.Replace("東京商店", """東京" & vbCrLf & "本店""")

        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        StringAssert.Contains(ex.Message, "2 行目")
        StringAssert.Contains(ex.Message, "店舗名")
        StringAssert.Contains(ex.Message, "改行")

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R11()

        ' テストデータの準備
        Dim row As String =
        CsvDataRow.Replace("東京商店", """東京商店")

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
             Sub()
                 ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
             End Sub)

        'エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("CSV形式が正しくありません。", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow(vbCrLf, False, DisplayName:="R12")>
    <DataRow(vbCrLf, True, DisplayName:="R13_CRLF")>
    <DataRow(vbLf, True, DisplayName:="R13_LF")>
    Public Sub R12_R13(newLine As String, hasNewLine As Boolean)
        ' テストデータの準備
        Me.CreateCsvFile(newLine:=newLine, hasLastNewLine:=hasNewLine)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    <DataRow("", DisplayName:="I01")>
    <DataRow(TestGuid1, DisplayName:="I02")>
    Public Sub I01_I02(receiptId_data As String)
        ' テストデータの準備
        Dim row As String = receiptId_data & CsvDataRow
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, receiptId:=receiptId_data)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I03()
        ' テストデータの準備
        Dim upperCase As String = TestGuid1.ToUpper()
        Dim row As String = upperCase & CsvDataRow

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, receiptId:=TestGuid1)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    <DataRow("-", "", DisplayName:="I04")>
    <DataRow(TestGuid1, "abc", DisplayName:="I06")>
    Public Sub I04_I06(original As String, replace As String)
        'テストデータの準備
        Dim guid As String = TestGuid1.Replace(original, replace)
        Dim row As String = guid & CsvDataRow

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I05()
        ' テストデータの準備
        Dim row As String = " " & CsvDataRow
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I07()
        ' テストデータの準備
        Dim guid As String = TestGuid1 & CsvDataRow
        Dim row As String = guid & vbCrLf & guid
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException = Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("レシートIDがCSV内で重複しています。", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I08()
        ' テストデータの準備
        Dim row1 As String = TestGuid1 & CsvDataRow
        Dim row2 As String = TestGuid1.ToUpper() & CsvDataRow
        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException = Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("レシートIDがCSV内で重複しています。", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I09()
        ' テストデータの準備
        Dim row1 As String = TestGuid1 & CsvDataRow
        Dim row2 As String = TestGuid1.Replace("-", "") & CsvDataRow
        Dim dataRows As String = row1 & vbCrLf & row2
        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException = Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I10()
        'テストデータの準備
        Dim dataRows As String = CsvDataRow & vbCrLf & CsvDataRow

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0))
        AssertRecord(result.Records(1))

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I11()
        'テストデータの準備
        Dim row1 As String = TestGuid1 & CsvDataRow
        Dim row2 As String = TestGuid2 & CsvDataRow

        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0), receiptId:=TestGuid1)
        AssertRecord(result.Records(1), receiptId:=TestGuid2)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I12()
        'テストデータの準備
        Dim row1 As String = Guid.Empty.ToString("D") & CsvDataRow

        Me.CreateCsvFile(dataRow:=row1)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        ' エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("全桁ゼロ", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    <DataRow("{", "}", DisplayName:="I13_波括弧")>
    <DataRow("(", ")", DisplayName:="I13_丸括弧")>
    <DataRow(" ", "", DisplayName:="I14_先頭空白")>
    <DataRow("", " ", DisplayName:="I14_末尾空白")>
    Public Sub I13_I14(prefix As String, suffix As String)
        'テストデータの準備
        Dim row As String = prefix & TestGuid1 & suffix & CsvDataRow

        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        ' エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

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
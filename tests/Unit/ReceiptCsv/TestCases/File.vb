Imports System.IO
Imports System.Text

Partial Public Class ReceiptCsvTests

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

End Class

Imports System.IO
Imports System.Text

<TestClass>
<TestCategory("File")>
Public Class FileTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    Public Sub RR_RE_F02()
        ' テストデータの準備
        Me.CreateCsvFile(encoding:=New UTF8Encoding(False))

        ' 実行・検証
        Me.AssertValidationError("UTF-8 BOM")
    End Sub

    <TestMethod>
    <DataRow(932, DisplayName:="RR_RE_F03")>
    <DataRow(1200, DisplayName:="RR_RE_F04")>
    Public Sub RR_RE_F03_F04(codePage As Integer)
        ' テストデータの準備
        Me.CreateCsvFile(encoding:=Encoding.GetEncoding(codePage))

        ' 実行・検証
        Me.AssertValidationError("UTF-8 BOM")
    End Sub

    <TestMethod>
    <DataRow(New Byte() {}, "UTF-8 BOM", DisplayName:="RR_RE_F05")>
    <DataRow(New Byte() {&HEF}, "UTF-8 BOM", DisplayName:="RR_RE_F06-1_1バイト")>
    <DataRow(New Byte() {&HEF, &HBB}, "UTF-8 BOM", DisplayName:="RR_RE_F06-2_2バイト")>
    <DataRow(New Byte() {&HEF, &HBB, &HBF}, "CSVヘッダー", DisplayName:="RR_RE_F07")>
    Public Sub RR_RE_F05_F07(bytes As Byte(), expectedMessage As String)
        ' テストデータの準備
        Me.CreateBinaryFile(bytes)

        ' 実行・検証
        Me.AssertValidationError(expectedMessage)
    End Sub

    <TestMethod>
    Public Sub RR_RE_F08()
        ' テストデータの準備
        Me.CreateCsvFile()
        Dim bytes As Byte() = File.ReadAllBytes(_csvFilePath)

        ' BOMとヘッダーを残し、店舗名の先頭バイトだけを不正な値に置き換える
        Dim byteIndex As Integer =
            Encoding.UTF8.GetPreamble().Length +
            Encoding.UTF8.GetByteCount(
                CsvHeader & vbCrLf & "," & DefaultPurchaseDateText & ",")
        bytes(byteIndex) = &HFF
        Me.CreateBinaryFile(bytes)

        ' 実行・検証
        Assert.ThrowsExactly(Of DecoderFallbackException)(
            Sub()
                ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)
    End Sub

    <TestMethod>
    Public Sub RR_RE_F09()
        ' テストデータの準備
        ' ファイルが存在しない場合を検証するため、専用フォルダーだけを使用する

        ' 実行・検証
        Assert.ThrowsExactly(Of FileNotFoundException)(
            Sub()
                ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)
    End Sub
End Class

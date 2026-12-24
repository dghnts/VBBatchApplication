<TestClass>
<TestCategory("Amount")>
Public Class AmountTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    <DataRow("-1200", -1200L, DisplayName:="RR_RE_A02")>
    <DataRow("0", 0L, DisplayName:="RR_RE_A03")>
    <DataRow("+1200", 1200L, DisplayName:="RR_RE_A04")>
    <DataRow("001200", 1200L, DisplayName:="RR_RE_A05")>
    <DataRow("9223372036854775807", Long.MaxValue, DisplayName:="RR_RE_A06")>
    <DataRow("-9223372036854775808", Long.MinValue, DisplayName:="RR_RE_A07")>
    Public Sub RR_RE_A02_A07(totalAmount As String, expectedTotalAmount As Long)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, totalAmount:=expectedTotalAmount)
    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="RR_RE_A08-1_空欄")>
    <DataRow(" ", DisplayName:="RR_RE_A08-2_半角空白")>
    <DataRow("　", DisplayName:="RR_RE_A08-3_全角空白")>
    <DataRow(vbTab, DisplayName:="RR_RE_A08-4_タブ")>
    Public Sub RR_RE_A08(totalAmount As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "合計金額", "空欄")
    End Sub

    <TestMethod>
    <DataRow("1200.5", DisplayName:="RR_RE_A09")>
    <DataRow("""1,200""", DisplayName:="RR_RE_A10")>
    <DataRow("￥1200", DisplayName:="RR_RE_A11")>
    <DataRow("１２００", DisplayName:="RR_RE_A12")>
    <DataRow("ABC", DisplayName:="RR_RE_A13")>
    <DataRow("1E3", DisplayName:="RR_RE_A14")>
    <DataRow("9223372036854775808", DisplayName:="RR_RE_A15")>
    <DataRow("-9223372036854775809", DisplayName:="RR_RE_A16")>
    Public Sub RR_RE_A09_A16(totalAmount As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "合計金額", "円単位の整数")
    End Sub

    <TestMethod>
    <DataRow(" ", "", DisplayName:="RR_RE_A17-1_先頭空白")>
    <DataRow("", " ", DisplayName:="RR_RE_A17-2_末尾空白")>
    <DataRow(" ", " ", DisplayName:="RR_RE_A17-3_両端空白")>
    Public Sub RR_RE_A17(prefix As String, suffix As String)
        ' テストデータの準備
        Dim totalAmount As String = prefix & DefaultTotalAmountText & suffix
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "合計金額", "空白")
    End Sub
End Class

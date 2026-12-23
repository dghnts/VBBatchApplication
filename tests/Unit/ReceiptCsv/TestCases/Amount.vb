<TestClass>
<TestCategory("Amount")>
Public Class AmountTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    <DataRow("-1200", -1200L, DisplayName:="A02")>
    <DataRow("0", 0L, DisplayName:="A03")>
    <DataRow("+1200", 1200L, DisplayName:="A04")>
    <DataRow("001200", 1200L, DisplayName:="A05")>
    <DataRow("9223372036854775807", Long.MaxValue, DisplayName:="A06")>
    <DataRow("-9223372036854775808", Long.MinValue, DisplayName:="A07")>
    Public Sub A02_A07(totalAmount As String, expectedTotalAmount As Long)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, totalAmount:=expectedTotalAmount)
    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="A08-1_空欄")>
    <DataRow(" ", DisplayName:="A08-2_半角空白")>
    <DataRow("　", DisplayName:="A08-3_全角空白")>
    <DataRow(vbTab, DisplayName:="A08-4_タブ")>
    Public Sub A08(totalAmount As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "合計金額", "空欄")
    End Sub

    <TestMethod>
    <DataRow("1200.5", DisplayName:="A09")>
    <DataRow("""1,200""", DisplayName:="A10")>
    <DataRow("￥1200", DisplayName:="A11")>
    <DataRow("１２００", DisplayName:="A12")>
    <DataRow("ABC", DisplayName:="A13")>
    <DataRow("1E3", DisplayName:="A14")>
    <DataRow("9223372036854775808", DisplayName:="A15")>
    <DataRow("-9223372036854775809", DisplayName:="A16")>
    Public Sub A09_A16(totalAmount As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "合計金額", "円単位の整数")
    End Sub

    <TestMethod>
    <DataRow(" ", "", DisplayName:="A17-1_先頭空白")>
    <DataRow("", " ", DisplayName:="A17-2_末尾空白")>
    <DataRow(" ", " ", DisplayName:="A17-3_両端空白")>
    Public Sub A17(prefix As String, suffix As String)
        ' テストデータの準備
        Dim totalAmount As String = prefix & DefaultTotalAmountText & suffix
        Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "合計金額", "空白")
    End Sub
End Class

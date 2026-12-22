Imports Microsoft.VisualStudio.TestTools.UnitTesting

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
    Sub A02_A07(amount As String, expectedAmount As Long)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(DefaultAmount, amount)
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, totalAmount:=expectedAmount)
    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="A08_empty")>
    <DataRow(" ", DisplayName:="A08_space")>
    <DataRow("　", DisplayName:="A08_zenkakuspace")>
    <DataRow(vbTab, DisplayName:="A08_tab")>
    Sub A08(amount As String)
        'テストデータの準備
        Dim row = CsvDataRow.Replace(DefaultAmount, amount)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
              Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("合計金額", ex.Message)
        Assert.Contains("空欄", ex.Message)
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
    Sub A09_A16(amount As String)
        'テストデータの準備
        Dim row = CsvDataRow.Replace(DefaultAmount, amount)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
              Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("合計金額", ex.Message)
        Assert.Contains("円単位の整数", ex.Message)
    End Sub

    <TestMethod>
    <DataRow(" ", "", DisplayName:="A17_before_space")>
    <DataRow("", " ", DisplayName:="A17_after_space")>
    <DataRow(" ", " ", DisplayName:="A17_both_space")>
    Sub A17(before As String, after As String)
        'テストデータの準備
        Dim amount As String = before & DefaultAmount & after
        Dim row = CsvDataRow.Replace(DefaultAmount, amount)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
              Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("合計金額", ex.Message)
        Assert.Contains("空白", ex.Message)
    End Sub

End Class

Imports System.Globalization

Partial Public Class ReceiptCsvTests

    <TestMethod>
    <TestCategory("PurchaseDate")>
    Sub D01()
        'テストデータの準備
        Me.CreateCsvFile()

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    Sub D02()
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(PurchaseDate, "2024-02-29")

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result, purchaseDate:=#2024-02-29#)
    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    <DataRow("2025-02-29", DisplayName:="D03")>
    <DataRow("2024-04-31", DisplayName:="D04")>
    <DataRow("2024-13-01", DisplayName:="D05")>
    <DataRow("2024-01-00", DisplayName:="D06")>
    <DataRow("2024/12/01", DisplayName:="D07")>
    <DataRow("2024-1-1", DisplayName:="D08")>
    <DataRow("2024-12-01 12:00:00", DisplayName:="D09")>
    Sub D03_D09(replace As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(PurchaseDate, replace)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("yyyy-MM-dd 形式", ex.Message)
    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    <DataRow("", DisplayName:="D10_empty")>
    <DataRow(" ", DisplayName:="D10_space")>
    <DataRow("　", DisplayName:="D10_zenkakuspace")>
    <DataRow(vbTab, DisplayName:="D10_tab")>
    Public Sub D10(replace As String)
        'テストデータの準備
        Dim dataRows As String = CsvDataRow.Replace(PurchaseDate, replace)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("空欄", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    <DataRow(" " & PurchaseDate, DisplayName:="D11_before")>
    <DataRow(PurchaseDate & " ", DisplayName:="D11_after")>
    Public Sub D11(replace As String)
        'テストデータの準備
        Dim dataRows As String = CsvDataRow.Replace(PurchaseDate, replace)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("yyyy-MM-dd 形式", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    Public Sub D12()
        'テストデータの準備
        Dim dataRows As String = CsvDataRow.Replace(PurchaseDate, "0001-01-01")

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        AssertDefaultRecord(result, purchaseDate:=#0001-01-01#)

    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    Public Sub D13()
        'テストデータの準備
        Dim dataRows As String = CsvDataRow.Replace(PurchaseDate, "9999-12-31")

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("未来日", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    Public Sub D14()
        'テストデータの準備
        Dim dataRows As String = CsvDataRow.Replace(PurchaseDate, "0000-01-01")

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("yyyy-MM-dd 形式", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("PurchaseDate")>
    Public Sub D15()
        'テストデータの準備
        Dim replaceDate As String =
            DateTime.Today.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)

        Dim dataRows As String =
            CsvDataRow.Replace(PurchaseDate, replaceDate)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("未来日", ex.Message)

    End Sub


    <TestMethod>
    <TestCategory("PurchaseDate")>
    <DataRow(-1, DisplayName:="D16")>
    <DataRow(0, DisplayName:="D17")>
    Public Sub D16_17(dateOffset As Integer)
        'テストデータの準備
        Dim expectedDate As DateTime = DateTime.Today.AddDays(dateOffset)
        Dim replaceDate As String = expectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        Dim dataRows As String = CsvDataRow.Replace(PurchaseDate, replaceDate)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result, purchaseDate:=expectedDate)

    End Sub

End Class
Imports System.Globalization

<TestClass>
<TestCategory("PurchaseDate")>
Public Class PurchaseDateTests
    Inherits ReceiptCsvTestBase


    <TestMethod>
    Sub D02()
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(purchaseDate:="2024-02-29")

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, purchaseDate:=#2024-02-29#)
    End Sub

    <TestMethod>
    <DataRow("2025-02-29", DisplayName:="D03")>
    <DataRow("2024-04-31", DisplayName:="D04")>
    <DataRow("2024-13-01", DisplayName:="D05")>
    <DataRow("2024-01-00", DisplayName:="D06")>
    <DataRow("2024/12/01", DisplayName:="D07")>
    <DataRow("2024-1-1", DisplayName:="D08")>
    <DataRow(DefaultPurchaseDateText & " 12:00:00", DisplayName:="D09")>
    Sub D03_D09(replace As String)
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(purchaseDate:=replace)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Me.AssertValidationError("2 行目", "購入日", "yyyy-MM-dd 形式")

    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="D10_empty")>
    <DataRow(" ", DisplayName:="D10_space")>
    <DataRow("　", DisplayName:="D10_zenkakuspace")>
    <DataRow(vbTab, DisplayName:="D10_tab")>
    Public Sub D10(replace As String)
        'テストデータの準備
        Dim dataRows As String = CreateCsvDataRow(purchaseDate:=replace)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("2 行目", "購入日", "空欄")

    End Sub

    <TestMethod>
    <DataRow(" " & DefaultPurchaseDateText, DisplayName:="D11_before")>
    <DataRow(DefaultPurchaseDateText & " ", DisplayName:="D11_after")>
    Public Sub D11(replace As String)
        'テストデータの準備
        Dim dataRows As String = CreateCsvDataRow(purchaseDate:=replace)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("2 行目", "購入日", "yyyy-MM-dd 形式")

    End Sub

    <TestMethod>
    Public Sub D12()
        'テストデータの準備
        Dim dataRows As String = CreateCsvDataRow(purchaseDate:="0001-01-01")

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, purchaseDate:=#0001-01-01#)

    End Sub

    <TestMethod>
    Public Sub D13()
        'テストデータの準備
        Dim dataRows As String = CreateCsvDataRow(purchaseDate:="9999-12-31")

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("2 行目", "購入日", "未来日")

    End Sub

    <TestMethod>
    Public Sub D14()
        'テストデータの準備
        Dim dataRows As String = CreateCsvDataRow(purchaseDate:="0000-01-01")

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("2 行目", "購入日", "yyyy-MM-dd 形式")

    End Sub

    <TestMethod>
    Public Sub D15()
        'テストデータの準備
        Dim replaceDate As String =
            DateTime.Today.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)

        Dim dataRows As String =
            CreateCsvDataRow(purchaseDate:=replaceDate)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("2 行目", "購入日", "未来日")

    End Sub


    <TestMethod>
    <DataRow(-1, DisplayName:="D16")>
    <DataRow(0, DisplayName:="D17")>
    Public Sub D16_17(dateOffset As Integer)
        'テストデータの準備
        Dim expectedDate As DateTime = DateTime.Today.AddDays(dateOffset)
        Dim replaceDate As String = expectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        Dim dataRows As String = CreateCsvDataRow(purchaseDate:=replaceDate)

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, purchaseDate:=expectedDate)

    End Sub

End Class
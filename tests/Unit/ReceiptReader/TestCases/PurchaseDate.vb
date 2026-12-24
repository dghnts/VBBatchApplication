Imports System.Globalization

<TestClass>
<TestCategory("PurchaseDate")>
Public Class PurchaseDateTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    Public Sub RR_RE_D02()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:="2024-02-29")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, purchaseDate:=#2024-02-29#)
    End Sub

    <TestMethod>
    <DataRow("2025-02-29", DisplayName:="RR_RE_D03")>
    <DataRow("2024-04-31", DisplayName:="RR_RE_D04")>
    <DataRow("2024-13-01", DisplayName:="RR_RE_D05")>
    <DataRow("2024-01-00", DisplayName:="RR_RE_D06")>
    <DataRow("2024/12/01", DisplayName:="RR_RE_D07")>
    <DataRow("2024-1-1", DisplayName:="RR_RE_D08")>
    <DataRow(DefaultPurchaseDateText & " 12:00:00", DisplayName:="RR_RE_D09")>
    Public Sub RR_RE_D03_D09(purchaseDate As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:=purchaseDate)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "購入日", "yyyy-MM-dd 形式")
    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="RR_RE_D10-1_空欄")>
    <DataRow(" ", DisplayName:="RR_RE_D10-2_半角空白")>
    <DataRow("　", DisplayName:="RR_RE_D10-3_全角空白")>
    <DataRow(vbTab, DisplayName:="RR_RE_D10-4_タブ")>
    Public Sub RR_RE_D10(purchaseDate As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:=purchaseDate)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "購入日", "空欄")
    End Sub

    <TestMethod>
    <DataRow(" " & DefaultPurchaseDateText, DisplayName:="RR_RE_D11-1_先頭空白")>
    <DataRow(DefaultPurchaseDateText & " ", DisplayName:="RR_RE_D11-2_末尾空白")>
    Public Sub RR_RE_D11(purchaseDate As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:=purchaseDate)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "購入日", "yyyy-MM-dd 形式")
    End Sub

    <TestMethod>
    Public Sub RR_RE_D12()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:="0001-01-01")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, purchaseDate:=#0001-01-01#)
    End Sub

    <TestMethod>
    Public Sub RR_RE_D13()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:="9999-12-31")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "購入日", "未来日")
    End Sub

    <TestMethod>
    Public Sub RR_RE_D14()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:="0000-01-01")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "購入日", "yyyy-MM-dd 形式")
    End Sub

    <TestMethod>
    Public Sub RR_RE_D15()
        ' テストデータの準備
        Dim referenceDate As Date = #2026-12-22#
        Dim purchaseDate As String =
            referenceDate.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        Dim row As String =
            Me.CreateCsvDataRow(purchaseDate:=purchaseDate)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories, referenceDate)
                End Sub)
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("未来日", ex.Message)
    End Sub

    <TestMethod>
    <DataRow(-1, DisplayName:="RR_RE_D16")>
    <DataRow(0, DisplayName:="RR_RE_D17")>
    Public Sub RR_RE_D16_D17(dateOffset As Integer)
        ' テストデータの準備
        Dim referenceDate As Date = #2026-12-22#
        Dim expectedPurchaseDate As DateTime = referenceDate.AddDays(dateOffset)
        Dim purchaseDate As String = expectedPurchaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        Dim row As String = Me.CreateCsvDataRow(purchaseDate:=purchaseDate)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories, referenceDate)

        ' 検証
        Me.AssertSingleRecord(result, purchaseDate:=expectedPurchaseDate)
    End Sub
End Class

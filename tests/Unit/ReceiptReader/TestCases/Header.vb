Imports System.CodeDom

<TestClass>
<TestCategory("Header")>
Public Class HeaderTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    Public Sub RR_RE_H02()
        ' テストデータの準備
        Me.CreateCsvFile(header:=Nothing)

        ' 実行・検証
        Me.AssertValidationError("1列目", "レシートID")
    End Sub

    <TestMethod>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法", DisplayName:="RR_RE_H03")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法,費目,備考", DisplayName:="RR_RE_H04")>
    Public Sub RR_RE_H03_H04(header As String)
        ' テストデータの準備
        Me.CreateCsvFile(header:=header)

        ' 実行・検証
        Me.AssertValidationError("CSVヘッダー", "6列")
    End Sub

    <TestMethod>
    <DataRow("レシートIE,購入日,店舗名,合計金額,支払方法,費目",
        1, "レシートID", DisplayName:="RR_RE_H05-1_レシートID")>
    <DataRow("レシートID,購入,店舗名,合計金額,支払方法,費目",
        2, "購入日", DisplayName:="RR_RE_H05-2_購入日")>
    <DataRow("レシートID,購入日,店舗,合計金額,支払方法,費目",
        3, "店舗名", DisplayName:="RR_RE_H05-3_店舗名")>
    <DataRow("レシートID,購入日,店舗名,合計,支払方法,費目",
        4, "合計金額", DisplayName:="RR_RE_H05-4_合計金額")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払,費目",
        5, "支払方法", DisplayName:="RR_RE_H05-5_支払方法")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法,費",
        6, "費目", DisplayName:="RR_RE_H05-6_費目")>
    <DataRow("レシートID,店舗名,購入日,合計金額,支払方法,費目",
        2, "購入日", DisplayName:="RR_RE_H06")>
    <DataRow("レシートID,購入日, 店舗名,合計金額,支払方法,費目",
        3, "店舗名", DisplayName:="RR_RE_H07-1_先頭空白")>
    <DataRow("レシートID,購入日,店舗名 ,合計金額,支払方法,費目",
        3, "店舗名", DisplayName:="RR_RE_H07-2_末尾空白")>
    Public Sub RR_RE_H05_H07(
        header As String,
        columnNumber As Integer,
        expectedHeader As String)
        ' テストデータの準備
        Me.CreateCsvFile(header:=header)

        ' 実行・検証
        Me.AssertValidationError($"{columnNumber}列目", expectedHeader)
    End Sub

    <TestMethod>
    Public Sub RR_RE_H08()
        ' テストデータの準備
        Dim header As String =
        """レシートID"",""購入日"",""店舗名"",""合計金額"",""支払方法"",""費目"""
        Me.CreateCsvFile(header:=header)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)
    End Sub

    <TestMethod>
    Public Sub RR_RE_H09()
        ' テストデータの準備
        Me.CreateCsvFile(header:="""" & CsvHeader)

        ' 実行・検証
        Me.AssertValidationError("CSVヘッダーの形式")
    End Sub

    <TestMethod>
    Public Sub RR_RE_H10()
        ' テストデータの準備
        Me.CreateCsvFile(hasDataRow:=False)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 0)
    End Sub
End Class

Imports System.Security.Cryptography.X509Certificates

<TestClass>
<TestCategory("DataRow")>
Public Class DataRowTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    Public Sub R02()
        ' テストデータの準備
        Dim row1 As String = Me.CreateCsvDataRow(storeName:="店舗A")
        Dim row2 As String = Me.CreateCsvDataRow(storeName:="店舗B")
        Dim rows As String =
            row1 & vbCrLf &
            row2
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行
        Dim result As ReceiptFile =
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 2)
        Me.AssertRecord(result.Records(0), storeName:="店舗A")
        Me.AssertRecord(result.Records(1), storeName:="店舗B")
    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="R03")>
    <DataRow(" ", DisplayName:="R04")>
    Public Sub R03_R04(blankLine As String)
        ' テストデータの準備
        Dim row1 As String = Me.CreateCsvDataRow(storeName:="店舗A")
        Dim row2 As String = Me.CreateCsvDataRow(storeName:="店舗B")
        Dim rows As String =
            row1 & vbCrLf &
            blankLine & vbCrLf &
            row2
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行
        Dim result As ReceiptFile =
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 2)
        Me.AssertRecord(result.Records(0), storeName:="店舗A")
        Me.AssertRecord(result.Records(1), storeName:="店舗B")
    End Sub

    <TestMethod>
    <DataRow(",2024-12-01,東京商店,1200,現金", DisplayName:="R05")>
    <DataRow(",2024-12-01,東京商店,1200,現金,食費,", DisplayName:="R06")>
    Public Sub R05_R06(row As String)
        ' テストデータの準備
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "列数が6列ではありません")
    End Sub

    <TestMethod>
    Public Sub R07()
        ' テストデータの準備
        Me.CreateCsvFile(dataRow:=",,,,,")

        ' 実行・検証
        Me.AssertValidationError("2 行目", "購入日", "空欄")
    End Sub

    <TestMethod>
    <DataRow("""東京,本店""", "東京,本店", DisplayName:="R08")>
    <DataRow("""東京""""本店""", "東京""本店", DisplayName:="R09")>
    Public Sub R08_R09(storeName As String, expectedStoreName As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:=storeName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, storeName:=expectedStoreName)
    End Sub

    <TestMethod>
    Public Sub R10()
        ' テストデータの準備
        Dim row As String =
            Me.CreateCsvDataRow(storeName:="""" & DefaultStoreName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "CSV形式が正しくありません")
    End Sub

    <TestMethod>
    <DataRow(vbCrLf, False, DisplayName:="R11")>
    <DataRow(vbCrLf, True, DisplayName:="R12-1_CRLF")>
    <DataRow(vbLf, True, DisplayName:="R12-2_LF")>
    Public Sub R11_R12(newLine As String, hasLastNewLine As Boolean)
        ' テストデータの準備
        Me.CreateCsvFile(newLine:=newLine, hasLastNewLine:=hasLastNewLine)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)
    End Sub
End Class

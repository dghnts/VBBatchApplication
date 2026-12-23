<TestClass>
<TestCategory("ReceiptId")>
Public Class ReceiptIdTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    <DataRow("", DisplayName:="I01")>
    <DataRow(TestGuid1, DisplayName:="I02")>
    Public Sub I01_I02(receiptId As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=receiptId)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, receiptId:=receiptId)
    End Sub

    <TestMethod>
    Public Sub I03()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=TestGuid1.ToUpper())
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, receiptId:=TestGuid1)
    End Sub

    <TestMethod>
    <DataRow("-", "", DisplayName:="I04")>
    <DataRow(TestGuid1, "abc", DisplayName:="I05")>
    Public Sub I04_I05(originalValue As String, replacementValue As String)
        ' テストデータの準備
        Dim receiptId As String = TestGuid1.Replace(originalValue, replacementValue)
        Dim row As String = Me.CreateCsvDataRow(receiptId:=receiptId)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")
    End Sub

    <TestMethod>
    Public Sub I06()
        ' テストデータの準備
        ' 空白だけのIDは仕様未確定のため、現行の動作を記録する
        Dim row As String = Me.CreateCsvDataRow(receiptId:=" ")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)
    End Sub

    <TestMethod>
    Public Sub I07()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=TestGuid1)
        Dim rows As String =
            row & vbCrLf &
            row
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行・検証
        Me.AssertValidationError("3 行目", "レシートID", "重複")
    End Sub

    <TestMethod>
    Public Sub I08()
        ' テストデータの準備
        Dim row1 As String = Me.CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = Me.CreateCsvDataRow(receiptId:=TestGuid1.ToUpper())
        Dim rows As String =
            row1 & vbCrLf &
            row2
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行・検証
        Me.AssertValidationError("3 行目", "レシートID", "重複")
    End Sub

    <TestMethod>
    Public Sub I09()
        ' テストデータの準備
        Dim row1 As String = Me.CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = Me.CreateCsvDataRow(receiptId:=TestGuid1.Replace("-", ""))
        Dim rows As String =
            row1 & vbCrLf &
            row2
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行・検証
        Me.AssertValidationError("3 行目", "レシートID", "GUID形式")
    End Sub

    <TestMethod>
    Public Sub I10()
        ' テストデータの準備
        Dim rows As String =
            Me.CreateCsvDataRow() & vbCrLf &
            Me.CreateCsvDataRow()
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行
        Dim result As ReceiptFile =
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 2)
        Me.AssertRecord(result.Records(0))
        Me.AssertRecord(result.Records(1))
    End Sub

    <TestMethod>
    Public Sub I11()
        ' テストデータの準備
        Dim row1 As String = Me.CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = Me.CreateCsvDataRow(receiptId:=TestGuid2)
        Dim rows As String =
            row1 & vbCrLf &
            row2
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行
        Dim result As ReceiptFile =
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 2)
        Me.AssertRecord(result.Records(0), receiptId:=TestGuid1)
        Me.AssertRecord(result.Records(1), receiptId:=TestGuid2)
    End Sub

    <TestMethod>
    Public Sub I12()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=Guid.Empty.ToString("D"))
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "全桁ゼロ")
    End Sub

    <TestMethod>
    <DataRow("{", "}", DisplayName:="I13-1_波括弧")>
    <DataRow("(", ")", DisplayName:="I13-2_丸括弧")>
    <DataRow(" ", "", DisplayName:="I14-1_先頭空白")>
    <DataRow("", " ", DisplayName:="I14-2_末尾空白")>
    Public Sub I13_I14(prefix As String, suffix As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=prefix & TestGuid1 & suffix)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")
    End Sub
End Class

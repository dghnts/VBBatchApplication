<TestClass>
<TestCategory("ReceiptId")>
Public Class ReceiptIdTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    <DataRow("", DisplayName:="RR_RE_I01")>
    <DataRow(TestGuid1, DisplayName:="RR_RE_I02")>
    Public Sub RR_RE_I01_I02(receiptId As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=receiptId)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, receiptId:=receiptId)
    End Sub

    <TestMethod>
    Public Sub RR_RE_I03()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=TestGuid1.ToUpper())
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, receiptId:=TestGuid1)
    End Sub

    <TestMethod>
    <DataRow("-", "", DisplayName:="RR_RE_I04")>
    <DataRow(TestGuid1, "abc", DisplayName:="RR_RE_I05")>
    Public Sub RR_RE_I04_I05(originalValue As String, replacementValue As String)
        ' テストデータの準備
        Dim receiptId As String = TestGuid1.Replace(originalValue, replacementValue)
        Dim row As String = Me.CreateCsvDataRow(receiptId:=receiptId)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")
    End Sub

    <TestMethod>
    Public Sub RR_RE_I06()
        ' テストデータの準備
        ' 空白だけのIDは仕様未確定のため、現行の動作を記録する
        Dim row As String = Me.CreateCsvDataRow(receiptId:=" ")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)
    End Sub

    <TestMethod>
    Public Sub RR_RE_I07()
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
    Public Sub RR_RE_I08()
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
    Public Sub RR_RE_I09()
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
    Public Sub RR_RE_I10()
        ' テストデータの準備
        Dim rows As String =
            Me.CreateCsvDataRow() & vbCrLf &
            Me.CreateCsvDataRow()
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 2)
        Me.AssertRecord(result(0))
        Me.AssertRecord(result(1))
    End Sub

    <TestMethod>
    Public Sub RR_RE_I11()
        ' テストデータの準備
        Dim row1 As String = Me.CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = Me.CreateCsvDataRow(receiptId:=TestGuid2)
        Dim rows As String =
            row1 & vbCrLf &
            row2
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertRecordCount(result, 2)
        Me.AssertRecord(result(0), receiptId:=TestGuid1)
        Me.AssertRecord(result(1), receiptId:=TestGuid2)
    End Sub

    <TestMethod>
    Public Sub RR_RE_I12()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=Guid.Empty.ToString("D"))
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "全桁ゼロ")
    End Sub

    <TestMethod>
    <DataRow("{", "}", DisplayName:="RR_RE_I13-1_波括弧")>
    <DataRow("(", ")", DisplayName:="RR_RE_I13-2_丸括弧")>
    <DataRow(" ", "", DisplayName:="RR_RE_I14-1_先頭空白")>
    <DataRow("", " ", DisplayName:="RR_RE_I14-2_末尾空白")>
    Public Sub RR_RE_I13_I14(prefix As String, suffix As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=prefix & TestGuid1 & suffix)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")
    End Sub
End Class

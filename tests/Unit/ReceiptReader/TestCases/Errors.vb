Imports System.IO

<TestClass>
<TestCategory("Errors")>
Public Class ErrorsTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    Public Sub RR_RE_E02()
        ' テストデータの準備
        Dim rows As String =
            Me.CreateCsvDataRow() & vbCrLf &
            Me.CreateCsvDataRow(purchaseDate:="")
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行・検証
        Me.AssertValidationError("3 行目", "購入日", "空欄")
    End Sub

    <TestMethod>
    Public Sub RR_RE_E03()
        ' テストデータの準備
        Dim rows As String =
            Me.CreateCsvDataRow(purchaseDate:="") & vbCrLf &
            Me.CreateCsvDataRow(totalAmount:="")
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行・検証
        Dim ex As ReceiptValidationException = Me.AssertValidationError("2 行目", "購入日", "空欄")
        Assert.IsFalse(ex.Message.Contains("合計金額"))
    End Sub

    <TestMethod>
    Public Sub RR_RE_E04()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:="abc", purchaseDate:="", storeName:="")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")
    End Sub

    <TestMethod>
    Public Sub RR_RE_E05()
        ' テストデータの準備
        Dim rows As String =
            Me.CreateCsvDataRow() & vbCrLf &
            Me.CreateCsvDataRow() & vbCrLf &
            Me.CreateCsvDataRow(totalAmount:="abc")
        Me.CreateCsvFile(dataRow:=rows)

        ' 実行・検証
        Me.AssertValidationError("4 行目", "合計金額", "円単位の整数")
    End Sub

    <TestMethod>
    Public Sub RR_RE_E06()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(category:="アクセサリー")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "費目", "選択肢")
    End Sub

    <TestMethod>
    Public Sub RR_RE_E07()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(receiptId:=TestGuid1)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result1 As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)
        Dim result2 As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result1, receiptId:=TestGuid1)
        Me.AssertSingleRecord(result2, receiptId:=TestGuid1)
    End Sub

    <TestMethod>
    Public Sub RR_RE_E08()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow()
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)

        ' 後片付けの前にCSVを削除し、ファイルが解放されていることを確認する
        Assert.IsTrue(File.Exists(_csvFilePath))
        File.Delete(_csvFilePath)
        Assert.IsFalse(File.Exists(_csvFilePath))
    End Sub

    <TestMethod>
    Public Sub RR_RE_E09()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:="")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "空欄")

        ' 後片付けの前にCSVを削除し、ファイルが解放されていることを確認する
        Assert.IsTrue(File.Exists(_csvFilePath))
        File.Delete(_csvFilePath)
        Assert.IsFalse(File.Exists(_csvFilePath))
    End Sub
End Class

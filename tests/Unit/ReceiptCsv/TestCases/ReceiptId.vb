<TestClass>
<TestCategory("ReceiptId")>
Public Class ReceiptIdTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    <DataRow("", DisplayName:="I01")>
    <DataRow(TestGuid1, DisplayName:="I02")>
    Public Sub I01_I02(receiptId_data As String)
        ' テストデータの準備
        Dim row As String = CreateCsvDataRow(receiptId:=receiptId_data)
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, receiptId:=receiptId_data)

    End Sub

    <TestMethod>
    Public Sub I03()
        ' テストデータの準備
        Dim row As String = CreateCsvDataRow(receiptId:=TestGuid1.ToUpper())

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, receiptId:=TestGuid1)

    End Sub

    <TestMethod>
    <DataRow("-", "", DisplayName:="I04")>
    <DataRow(TestGuid1, "abc", DisplayName:="I06")>
    Public Sub I04_I06(original As String, replace As String)
        'テストデータの準備
        Dim guid As String = TestGuid1.Replace(original, replace)
        Dim row As String = CreateCsvDataRow(receiptId:=guid)

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")

    End Sub

    <TestMethod>
    Public Sub I05()
        ' テストデータの準備
        Dim row As String = CreateCsvDataRow(receiptId:=" ")
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    Public Sub I07()
        ' テストデータの準備
        Dim guid As String = CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row As String = guid & vbCrLf & guid
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Me.AssertValidationError("3 行目", "レシートID", "重複")

    End Sub

    <TestMethod>
    Public Sub I08()
        ' テストデータの準備
        Dim row1 As String = CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = CreateCsvDataRow(receiptId:=TestGuid1.ToUpper())
        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("3 行目", "レシートID", "重複")

    End Sub

    <TestMethod>
    Public Sub I09()
        ' テストデータの準備
        Dim row1 As String = CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = CreateCsvDataRow(receiptId:=TestGuid1.Replace("-", ""))
        Dim dataRows As String = row1 & vbCrLf & row2
        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Me.AssertValidationError("3 行目", "レシートID", "GUID形式")

    End Sub

    <TestMethod>
    Public Sub I10()
        'テストデータの準備
        Dim dataRows As String = CreateCsvDataRow & vbCrLf & CreateCsvDataRow

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0))
        AssertRecord(result.Records(1))

    End Sub

    <TestMethod>
    Public Sub I11()
        'テストデータの準備
        Dim row1 As String = CreateCsvDataRow(receiptId:=TestGuid1)
        Dim row2 As String = CreateCsvDataRow(receiptId:=TestGuid2)

        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0), receiptId:=TestGuid1)
        AssertRecord(result.Records(1), receiptId:=TestGuid2)

    End Sub

    <TestMethod>
    Public Sub I12()
        'テストデータの準備
        Dim row1 As String = CreateCsvDataRow(receiptId:=Guid.Empty.ToString("D"))

        Me.CreateCsvFile(dataRow:=row1)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "全桁ゼロ")

    End Sub

    <TestMethod>
    <DataRow("{", "}", DisplayName:="I13_波括弧")>
    <DataRow("(", ")", DisplayName:="I13_丸括弧")>
    <DataRow(" ", "", DisplayName:="I14_先頭空白")>
    <DataRow("", " ", DisplayName:="I14_末尾空白")>
    Public Sub I13_I14(prefix As String, suffix As String)
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(receiptId:=prefix & TestGuid1 & suffix)

        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "レシートID", "GUID形式")

    End Sub

End Class
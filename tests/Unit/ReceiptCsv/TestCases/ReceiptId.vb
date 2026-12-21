Partial Public Class ReceiptCsvTests

    <TestMethod>
    <TestCategory("ReceiptId")>
    <DataRow("", DisplayName:="I01")>
    <DataRow(TestGuid1, DisplayName:="I02")>
    Public Sub I01_I02(receiptId_data As String)
        ' テストデータの準備
        Dim row As String = receiptId_data & CsvDataRow
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, receiptId:=receiptId_data)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I03()
        ' テストデータの準備
        Dim upperCase As String = TestGuid1.ToUpper()
        Dim row As String = upperCase & CsvDataRow

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result, receiptId:=TestGuid1)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    <DataRow("-", "", DisplayName:="I04")>
    <DataRow(TestGuid1, "abc", DisplayName:="I06")>
    Public Sub I04_I06(original As String, replace As String)
        'テストデータの準備
        Dim guid As String = TestGuid1.Replace(original, replace)
        Dim row As String = guid & CsvDataRow

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I05()
        ' テストデータの準備
        Dim row As String = " " & CsvDataRow
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I07()
        ' テストデータの準備
        Dim guid As String = TestGuid1 & CsvDataRow
        Dim row As String = guid & vbCrLf & guid
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException = Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("レシートIDがCSV内で重複しています。", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I08()
        ' テストデータの準備
        Dim row1 As String = TestGuid1 & CsvDataRow
        Dim row2 As String = TestGuid1.ToUpper() & CsvDataRow
        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException = Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("レシートIDがCSV内で重複しています。", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I09()
        ' テストデータの準備
        Dim row1 As String = TestGuid1 & CsvDataRow
        Dim row2 As String = TestGuid1.Replace("-", "") & CsvDataRow
        Dim dataRows As String = row1 & vbCrLf & row2
        Me.CreateCsvFile(dataRow:=dataRows)

        '実行・検証
        Dim ex As ReceiptValidationException = Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    Public Sub I10()
        'テストデータの準備
        Dim dataRows As String = CsvDataRow & vbCrLf & CsvDataRow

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
    <TestCategory("ReceiptId")>
    Public Sub I11()
        'テストデータの準備
        Dim row1 As String = TestGuid1 & CsvDataRow
        Dim row2 As String = TestGuid2 & CsvDataRow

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
    <TestCategory("ReceiptId")>
    Public Sub I12()
        'テストデータの準備
        Dim row1 As String = Guid.Empty.ToString("D") & CsvDataRow

        Me.CreateCsvFile(dataRow:=row1)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        ' エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("全桁ゼロ", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("ReceiptId")>
    <DataRow("{", "}", DisplayName:="I13_波括弧")>
    <DataRow("(", ")", DisplayName:="I13_丸括弧")>
    <DataRow(" ", "", DisplayName:="I14_先頭空白")>
    <DataRow("", " ", DisplayName:="I14_末尾空白")>
    Public Sub I13_I14(prefix As String, suffix As String)
        'テストデータの準備
        Dim row As String = prefix & TestGuid1 & suffix & CsvDataRow

        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        ' エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

    End Sub

End Class

Partial Public Class ReceiptCsvTests

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R01()

        ' テストデータの準備
        Me.CreateCsvFile()

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R02()

        ' テストデータの準備
        Dim row1 As String = CsvDataRow.Replace("東京商店", "店舗A")
        Dim row2 As String = CsvDataRow.Replace("東京商店", "店舗B")

        Dim dataRows As String = row1 & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0), "店舗A")
        AssertRecord(result.Records(1), "店舗B")

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow("", DisplayName:="R03")>
    <DataRow(" ", DisplayName:="R04")>
    Public Sub R03_R04(blankLine As String)
        'テストデータの準備
        Dim row1 As String = CsvDataRow.Replace("東京商店", "店舗A")
        Dim row2 As String = CsvDataRow.Replace("東京商店", "店舗B")

        Dim dataRows As String = row1 & vbCrLf & blankLine & vbCrLf & row2

        Me.CreateCsvFile(dataRow:=dataRows)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(2, result.Records.Count)

        AssertRecord(result.Records(0), "店舗A")
        AssertRecord(result.Records(1), "店舗B")

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow(",食費", "", DisplayName:="R05")>
    <DataRow("食費", "食費,", DisplayName:="R06")>
    Public Sub R05_R06(original As String, replace As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(original, replace)

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
             Sub()
                 ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
             End Sub)

        'エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("列数が6列ではありません", ex.Message)
    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R07()
        'テストデータの準備
        Me.CreateCsvFile(dataRow:=",,,,,")

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        'エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("「購入日」が空欄です", ex.Message)
    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow("""東京,本店""", "東京,本店", DisplayName:="R08")>
    <DataRow("""東京""""本店""", "東京""本店", DisplayName:="R09")>
    Public Sub R08_R09(replace As String, expected As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace("東京商店", replace)

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Assert.IsNotNull(result)
        Assert.AreEqual(1, result.Records.Count)
        AssertRecord(result.Records(0), expected)

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R10()

        ' テストデータの準備
        Dim row As String =
        CsvDataRow.Replace("東京商店", """東京" & vbCrLf & "本店""")

        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        StringAssert.Contains(ex.Message, "2 行目")
        StringAssert.Contains(ex.Message, "店舗名")
        StringAssert.Contains(ex.Message, "改行")

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    Public Sub R11()

        ' テストデータの準備
        Dim row As String =
        CsvDataRow.Replace("東京商店", """東京商店")

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
             Sub()
                 ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
             End Sub)

        'エラーメッセージの検証
        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("CSV形式が正しくありません。", ex.Message)

    End Sub

    <TestMethod>
    <TestCategory("DataRow")>
    <DataRow(vbCrLf, False, DisplayName:="R12")>
    <DataRow(vbCrLf, True, DisplayName:="R13_CRLF")>
    <DataRow(vbLf, True, DisplayName:="R13_LF")>
    Public Sub R12_R13(newLine As String, hasNewLine As Boolean)
        ' テストデータの準備
        Me.CreateCsvFile(newLine:=newLine, hasLastNewLine:=hasNewLine)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertDefaultRecord(result)

    End Sub

End Class

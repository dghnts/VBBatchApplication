Partial Public Class ReceiptCsvTests

    <TestMethod>
    <TestCategory("Header")>
    Sub H01()
        'テストデータの準備
        Me.CreateCsvFile()

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H02()

        ' テストデータの準備
        Me.CreateCsvFile(header:=Nothing)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        ' エラーメッセージの検証
        StringAssert.Contains(ex.Message, "1列目")
        StringAssert.Contains(ex.Message, "レシートID")

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法", DisplayName:="H03")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法,費目,備考", DisplayName:="H04")>
    Sub H03_H04(test_header As String)
        'テストデータの準備
        Me.CreateCsvFile(header:=test_header)

        '実行・検証
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    <DataRow("レシートIE,購入日,店舗名,合計金額,支払方法,費目",
         1, "レシートID", DisplayName:="H05_レシートID")>
    <DataRow("レシートID,購入,店舗名,合計金額,支払方法,費目",
         2, "購入日", DisplayName:="H05_購入日")>
    <DataRow("レシートID,購入日,店舗,合計金額,支払方法,費目",
         3, "店舗名", DisplayName:="H05_店舗名")>
    <DataRow("レシートID,購入日,店舗名,合計,支払方法,費目",
         4, "合計金額", DisplayName:="H05_合計金額")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払,費目",
         5, "支払方法", DisplayName:="H05_支払方法")>
    <DataRow("レシートID,購入日,店舗名,合計金額,支払方法,費",
         6, "費目", DisplayName:="H05_費目")>
    <DataRow("レシートID,店舗名,購入日,合計金額,支払方法,費目",
         2, "購入日", DisplayName:="H06")>
    <DataRow("レシートID,購入日, 店舗名,合計金額,支払方法,費目",
         3, "店舗名", DisplayName:="H07_before")>
    <DataRow("レシートID,購入日,店舗名 ,合計金額,支払方法,費目",
         3, "店舗名", DisplayName:="H07_after")>
    Public Sub H05(testHeader As String,
               columnNumber As Integer,
               expectedHeader As String)

        ' テストデータの準備
        Me.CreateCsvFile(header:=testHeader)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        ' エラーメッセージの検証
        StringAssert.Contains(ex.Message, $"{columnNumber}列目")
        StringAssert.Contains(ex.Message, expectedHeader)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H08()

        ' テストデータの準備
        Dim header As String =
        """レシートID"",""購入日"",""店舗名"",""合計金額"",""支払方法"",""費目"""

        Me.CreateCsvFile(header:=header)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        AssertDefaultRecord(result)

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H09()

        ' テストデータの準備
        Me.CreateCsvFile(header:="""" & CsvHeader)

        ' 実行・検証
        Dim ex As ReceiptValidationException =
        Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        StringAssert.Contains(ex.Message, "CSVヘッダーの形式")

    End Sub

    <TestMethod>
    <TestCategory("Header")>
    Public Sub H10()

        ' テストデータの準備
        Me.CreateCsvFile(dataRow:=Nothing)

        ' 実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Assert.IsNotNull(result)
        Assert.AreEqual(0, result.Records.Count)

    End Sub

End Class

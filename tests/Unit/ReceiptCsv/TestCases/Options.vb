<TestClass>
<TestCategory("Options")>
Public Class OptionsTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    <DataRow(DefaultPaymentMethod, "", DefaultCategory, DisplayName:="O02_paymentMethod")>
    <DataRow(DefaultCategory, DefaultPaymentMethod, "", DisplayName:="O02_category")>
    Sub O02(original As String, paymentMethod As String, category As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(original, "")
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result, paymentMethod:=paymentMethod, category:=category)
    End Sub

    <TestMethod>
    <DataRow(DefaultPaymentMethod, "Quoカード", "支払方法", DisplayName:="O03_paymentMethod")>
    <DataRow(DefaultCategory, "アクセサリー", "費目", DisplayName:="O03_category")>
    <DataRow(DefaultPaymentMethod, "card", "支払方法", DisplayName:="O06_paymentMethod")>
    <DataRow(DefaultCategory, "food", "費目", DisplayName:="O06_category")>
    Sub O03_O06(original As String, replace As String, name As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(original, replace)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains(name, ex.Message)
        Assert.Contains("選択肢", ex.Message)

    End Sub

    <TestMethod>
    <DataRow(DefaultPaymentMethod, " ", "支払方法", DisplayName:="O04_paymentMethod")>
    <DataRow(DefaultCategory, " ", "費目", DisplayName:="O04_category")>
    <DataRow(DefaultPaymentMethod, " 現金", "支払方法", DisplayName:="O05_paymentMethod_before")>
    <DataRow(DefaultCategory, " 食費", "費目", DisplayName:="O05_category_before")>
    <DataRow(DefaultPaymentMethod, "現金 ", "支払方法", DisplayName:="O05_paymentMethod_after")>
    <DataRow(DefaultCategory, "食費 ", "費目", DisplayName:="O05_category_after")>
    Sub O04_O05(original As String, replace As String, name As String)
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(original, replace)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains(name, ex.Message)
        Assert.Contains("空白", ex.Message)

    End Sub

    <TestMethod>
    <DataRow("支払方法", DisplayName:="O07_paymentMethod")>
    <DataRow("費目", DisplayName:="O07_category")>
    Sub O07(name As String)
        'テストデータの準備
        Dim target As ISet(Of String) =
        If(name = "支払方法", _paymentMethods, _categories)

        target.Clear()
        Me.CreateCsvFile()

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains(name, ex.Message)
        Assert.Contains("選択肢", ex.Message)

    End Sub

    <TestMethod>
    <DataRow("支払方法", "", DefaultCategory, DisplayName:="O08_paymentMethod")>
    <DataRow("費目", DefaultPaymentMethod, "", DisplayName:="O08_category")>
    Sub O08(name As String, paymentMethod As String, category As String)
        'テストデータの準備
        Dim target As ISet(Of String)
        Dim replace_column As String
        Dim row As String
        If (name = "支払方法") Then
            target = _paymentMethods
            replace_column = DefaultPaymentMethod
        Else
            target = _categories
            replace_column = DefaultCategory
        End If

        target.Clear()
        row = CsvDataRow.Replace(replace_column, "")

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result, paymentMethod:=paymentMethod, category:=category)

    End Sub

    <TestMethod>
    Sub O09()
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(DefaultPaymentMethod, "").Replace(DefaultCategory, "")
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result, paymentMethod:="", category:="")
    End Sub

    <TestMethod>
    Sub O10()
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(
            DefaultPaymentMethod & "," & DefaultCategory,
            DefaultCategory & "," & DefaultPaymentMethod)

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub
        )

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("支払方法", ex.Message)
        Assert.Contains("選択肢", ex.Message)
    End Sub

End Class
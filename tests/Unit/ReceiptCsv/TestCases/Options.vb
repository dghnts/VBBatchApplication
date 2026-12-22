<TestClass>
<TestCategory("Options")>
Public Class OptionsTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    <DataRow("", DefaultCategory, DisplayName:="O02_paymentMethod")>
    <DataRow(DefaultPaymentMethod, "", DisplayName:="O02_category")>
    Sub O02(paymentMethod As String, category As String)
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, paymentMethod:=paymentMethod, category:=category)
    End Sub

    <TestMethod>
    <DataRow("Quoカード", DefaultCategory, "支払方法", DisplayName:="O03_paymentMethod")>
    <DataRow(DefaultPaymentMethod, "アクセサリー", "費目", DisplayName:="O03_category")>
    <DataRow("card", DefaultCategory, "支払方法", DisplayName:="O06_paymentMethod")>
    <DataRow(DefaultPaymentMethod, "food", "費目", DisplayName:="O06_category")>
    Sub O03_O06(paymentMethod As String, category As String, name As String)
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Me.AssertValidationError("2 行目", name, "選択肢")

    End Sub

    <TestMethod>
    <DataRow(" ", DefaultCategory, "支払方法", DisplayName:="O04_paymentMethod")>
    <DataRow(DefaultPaymentMethod, " ", "費目", DisplayName:="O04_category")>
    <DataRow(" 現金", DefaultCategory, "支払方法", DisplayName:="O05_paymentMethod_before")>
    <DataRow(DefaultPaymentMethod, " 食費", "費目", DisplayName:="O05_category_before")>
    <DataRow("現金 ", DefaultCategory, "支払方法", DisplayName:="O05_paymentMethod_after")>
    <DataRow(DefaultPaymentMethod, "食費 ", "費目", DisplayName:="O05_category_after")>
    Sub O04_O05(paymentMethod As String, category As String, name As String)
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Me.AssertValidationError("2 行目", name, "空白")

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
        Me.AssertValidationError("2 行目", name, "選択肢")

    End Sub

    <TestMethod>
    <DataRow("支払方法", "", DefaultCategory, DisplayName:="O08_paymentMethod")>
    <DataRow("費目", DefaultPaymentMethod, "", DisplayName:="O08_category")>
    Sub O08(name As String, paymentMethod As String, category As String)
        'テストデータの準備
        Dim target As ISet(Of String)
        Dim row As String
        If (name = "支払方法") Then
            target = _paymentMethods
        Else
            target = _categories
        End If

        target.Clear()
        row = CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)

        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, paymentMethod:=paymentMethod, category:=category)

    End Sub

    <TestMethod>
    Sub O09()
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(paymentMethod:="", category:="")
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, paymentMethod:="", category:="")
    End Sub

    <TestMethod>
    Sub O10()
        'テストデータの準備
        Dim row As String = CreateCsvDataRow(paymentMethod:=DefaultCategory, category:=DefaultPaymentMethod)

        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Me.AssertValidationError("2 行目", "支払方法", "選択肢")

    End Sub

End Class
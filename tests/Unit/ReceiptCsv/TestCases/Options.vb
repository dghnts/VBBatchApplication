<TestClass>
<TestCategory("Options")>
Public Class OptionsTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    <DataRow("", DefaultCategory, DisplayName:="O02-1_支払方法")>
    <DataRow(DefaultPaymentMethod, "", DisplayName:="O02-2_費目")>
    Public Sub O02(paymentMethod As String, category As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, paymentMethod:=paymentMethod, category:=category)
    End Sub

    <TestMethod>
    <DataRow("Quoカード", DefaultCategory, "支払方法", DisplayName:="O03-1_支払方法")>
    <DataRow(DefaultPaymentMethod, "アクセサリー", "費目", DisplayName:="O03-2_費目")>
    <DataRow("card", DefaultCategory, "支払方法", DisplayName:="O04-1_支払方法")>
    <DataRow(DefaultPaymentMethod, "food", "費目", DisplayName:="O04-2_費目")>
    Public Sub O03_O04(paymentMethod As String, category As String, fieldName As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", fieldName, "選択肢")
    End Sub

    <TestMethod>
    <DataRow(" ", DefaultCategory, "支払方法", DisplayName:="O05-1_支払方法")>
    <DataRow(DefaultPaymentMethod, " ", "費目", DisplayName:="O05-2_費目")>
    <DataRow(" 現金", DefaultCategory, "支払方法", DisplayName:="O06-1_支払方法先頭空白")>
    <DataRow("現金 ", DefaultCategory, "支払方法", DisplayName:="O06-2_支払方法末尾空白")>
    <DataRow(DefaultPaymentMethod, " 食費", "費目", DisplayName:="O06-3_費目先頭空白")>
    <DataRow(DefaultPaymentMethod, "食費 ", "費目", DisplayName:="O06-4_費目末尾空白")>
    Public Sub O05_O06(paymentMethod As String, category As String, fieldName As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", fieldName, "空白")
    End Sub

    <TestMethod>
    <DataRow("支払方法", DisplayName:="O07-1_支払方法")>
    <DataRow("費目", DisplayName:="O07-2_費目")>
    Public Sub O07(fieldName As String)
        ' テストデータの準備
        Dim targetOptions As ISet(Of String) =
            If(fieldName = "支払方法", _paymentMethods, _categories)
        targetOptions.Clear()
        Me.CreateCsvFile()

        ' 実行・検証
        Me.AssertValidationError("2 行目", fieldName, "選択肢")
    End Sub

    <TestMethod>
    <DataRow("支払方法", "", DefaultCategory, DisplayName:="O08-1_支払方法")>
    <DataRow("費目", DefaultPaymentMethod, "", DisplayName:="O08-2_費目")>
    Public Sub O08(fieldName As String, paymentMethod As String, category As String)
        ' テストデータの準備
        Dim targetOptions As ISet(Of String)
        Dim row As String
        If (fieldName = "支払方法") Then
            targetOptions = _paymentMethods
        Else
            targetOptions = _categories
        End If
        targetOptions.Clear()
        row = Me.CreateCsvDataRow(paymentMethod:=paymentMethod, category:=category)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, paymentMethod:=paymentMethod, category:=category)
    End Sub

    <TestMethod>
    Public Sub O09()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(paymentMethod:="", category:="")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, paymentMethod:="", category:="")
    End Sub

    <TestMethod>
    Public Sub O10()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(paymentMethod:=DefaultCategory, category:=DefaultPaymentMethod)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "支払方法", "選択肢")
    End Sub
End Class

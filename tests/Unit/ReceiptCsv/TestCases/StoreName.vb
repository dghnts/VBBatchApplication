<TestClass>
<TestCategory("StoreName")>
Public Class StoreNameTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    Sub S02()
        'テストデータの準備
        Dim data = CreateCsvDataRow(storeName:="ABC-123&Co.")
        Me.CreateCsvFile(dataRow:=data)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, storeName:="ABC-123&Co.")

    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="S03_empty")>
    <DataRow(" ", DisplayName:="S03_space")>
    <DataRow("　", DisplayName:="S03_zenkakuspace")>
    <DataRow(vbTab, DisplayName:="S03_tab")>
    Sub S03(replace As String)
        'テストデータの準備
        Dim data = CreateCsvDataRow(storeName:=replace)
        Me.CreateCsvFile(dataRow:=data)

        '実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "空欄")

    End Sub

    <TestMethod>
    <DataRow(" 東京", DisplayName:="S04_before_space")>
    <DataRow("東京 ", DisplayName:="S04_after_space")>
    <DataRow(" 東京 ", DisplayName:="S04_both_space")>
    <DataRow("　東京", DisplayName:="S04_before_zenkaku")>
    <DataRow("東京　", DisplayName:="S04_after_zenkaku")>
    <DataRow("　東京　", DisplayName:="S04_both_zenkaku")>
    Sub S04(replace As String)
        'テストデータの準備
        Dim data = CreateCsvDataRow(storeName:=replace)
        Me.CreateCsvFile(dataRow:=data)

        '実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "空白")

    End Sub

    <TestMethod>
    Sub S05()
        'テストデータの準備
        Dim data = CreateCsvDataRow(storeName:="店")
        Me.CreateCsvFile(dataRow:=data)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, storeName:="店")

    End Sub

    <TestMethod>
    Public Sub S06()

        ' テストデータの準備
        Dim longStoreName As String = New String("店"c, 101)
        Dim data = CreateCsvDataRow(storeName:=longStoreName)

        Me.CreateCsvFile(dataRow:=data)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "100文字")

    End Sub

    <TestMethod>
    <DataRow(99, DisplayName:="S07")>
    <DataRow(100, DisplayName:="S08")>
    Sub S07_S08(repeat As Integer)
        'テストデータの準備
        Dim longStoreName As String = New String("店"c, repeat)
        Dim data = CreateCsvDataRow(storeName:=longStoreName)
        Me.CreateCsvFile(dataRow:=data)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, storeName:=longStoreName)

    End Sub

    <TestMethod>
    <DataRow("東京 本店", DisplayName:="S09_space")>
    <DataRow("東京　本店", DisplayName:="S09_zenkakuspace")>
    Sub S09(replace As String)
        'テストデータの準備
        Dim data = CreateCsvDataRow(storeName:=replace)
        Me.CreateCsvFile(dataRow:=data)

        '実行
        Dim result As ReceiptFile = ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        Me.AssertSingleRecord(result, storeName:=replace)

    End Sub

    <TestMethod>
    <DataRow(vbCrLf, DisplayName:="S10_CRLF")>
    <DataRow(vbCr, DisplayName:="S10_CR")>
    <DataRow(vbLf, DisplayName:="S10_LF")>
    Public Sub S10(newLine As String)
        ' 引用符で囲み、改行を店舗名の一部として読み込ませる
        Dim data = CreateCsvDataRow(storeName:="""東京" & newLine & "本店""")
        Me.CreateCsvFile(dataRow:=data)

        Me.AssertValidationError("2 行目", "店舗名", "改行")

    End Sub

End Class

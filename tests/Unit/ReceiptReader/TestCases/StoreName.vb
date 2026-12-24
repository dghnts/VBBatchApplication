<TestClass>
<TestCategory("StoreName")>
Public Class StoreNameTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    Public Sub RR_RE_S02()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:="ABC-123&Co.")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, storeName:="ABC-123&Co.")
    End Sub

    <TestMethod>
    <DataRow("", DisplayName:="RR_RE_S03-1_空欄")>
    <DataRow(" ", DisplayName:="RR_RE_S03-2_半角空白")>
    <DataRow("　", DisplayName:="RR_RE_S03-3_全角空白")>
    <DataRow(vbTab, DisplayName:="RR_RE_S03-4_タブ")>
    Public Sub RR_RE_S03(storeName As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:=storeName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "空欄")
    End Sub

    <TestMethod>
    <DataRow(" 東京", DisplayName:="RR_RE_S04-1_先頭半角空白")>
    <DataRow("東京 ", DisplayName:="RR_RE_S04-2_末尾半角空白")>
    <DataRow(" 東京 ", DisplayName:="RR_RE_S04-3_両端半角空白")>
    <DataRow("　東京", DisplayName:="RR_RE_S04-4_先頭全角空白")>
    <DataRow("東京　", DisplayName:="RR_RE_S04-5_末尾全角空白")>
    <DataRow("　東京　", DisplayName:="RR_RE_S04-6_両端全角空白")>
    Public Sub RR_RE_S04(storeName As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:=storeName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "空白")
    End Sub

    <TestMethod>
    Public Sub RR_RE_S05()
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:="店")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, storeName:="店")
    End Sub

    <TestMethod>
    Public Sub RR_RE_S06()
        ' テストデータの準備
        Dim longStoreName As String = New String("店"c, 101)
        Dim row As String = Me.CreateCsvDataRow(storeName:=longStoreName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "100文字")
    End Sub

    <TestMethod>
    <DataRow(99, DisplayName:="RR_RE_S07")>
    <DataRow(100, DisplayName:="RR_RE_S08")>
    Public Sub RR_RE_S07_S08(repeatCount As Integer)
        ' テストデータの準備
        Dim longStoreName As String = New String("店"c, repeatCount)
        Dim row As String = Me.CreateCsvDataRow(storeName:=longStoreName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, storeName:=longStoreName)
    End Sub

    <TestMethod>
    <DataRow("東京 本店", DisplayName:="RR_RE_S09-1_半角空白")>
    <DataRow("東京　本店", DisplayName:="RR_RE_S09-2_全角空白")>
    Public Sub RR_RE_S09(storeName As String)
        ' テストデータの準備
        Dim row As String = Me.CreateCsvDataRow(storeName:=storeName)
        Me.CreateCsvFile(dataRow:=row)

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) = ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result, storeName:=storeName)
    End Sub

    <TestMethod>
    <DataRow(vbCrLf, DisplayName:="RR_RE_S10-1_CRLF")>
    <DataRow(vbCr, DisplayName:="RR_RE_S10-2_CR")>
    <DataRow(vbLf, DisplayName:="RR_RE_S10-3_LF")>
    Public Sub RR_RE_S10(newLine As String)
        ' テストデータの準備
        ' 引用符で囲み、改行を店舗名の一部として読み込ませる
        Dim row As String = Me.CreateCsvDataRow(storeName:="""東京" & newLine & "本店""")
        Me.CreateCsvFile(dataRow:=row)

        ' 実行・検証
        Me.AssertValidationError("2 行目", "店舗名", "改行")
    End Sub
End Class

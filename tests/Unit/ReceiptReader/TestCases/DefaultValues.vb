<TestClass>
<TestCategory("DefaultValues")>
Public Class DefaultValuesTests
    Inherits ReceiptReaderTestBase

    <TestMethod>
    Public Sub RR_RE_DV01()
        ' テストデータの準備
        Me.CreateCsvFile()

        ' 実行
        Dim result As IReadOnlyList(Of ReceiptRecord) =
            ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)
    End Sub
End Class

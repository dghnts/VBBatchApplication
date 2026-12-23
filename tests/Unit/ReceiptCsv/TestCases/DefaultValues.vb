<TestClass>
<TestCategory("DefaultValues")>
Public Class DefaultValuesTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    Public Sub DV01()
        ' テストデータの準備
        Me.CreateCsvFile()

        ' 実行
        Dim result As ReceiptFile =
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        ' 検証
        Me.AssertSingleRecord(result)
    End Sub
End Class

<TestClass>
<TestCategory("DefaultValues")>
Public Class DefaultValuesTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    Public Sub DV01()
        Me.CreateCsvFile()

        Dim result As ReceiptFile =
            ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        Me.AssertSingleRecord(result)
    End Sub

End Class

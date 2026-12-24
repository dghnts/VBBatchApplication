Option Strict On

Namespace Csv
    Friend Module ReceiptWriter
        Public Sub WriteTemplate(path As String)
            CsvWriter.WriteRows(path, New String()() {ReceiptSchema.Headers()})
        End Sub

        Public Sub WriteCorrections(outputPath As String, records As IEnumerable(Of ReceiptRecord))
            Dim rows As New List(Of String()) From {ReceiptSchema.Headers()}
            For Each receipt In records
                rows.Add(New String() {
                    receipt.ReceiptId,
                    receipt.PurchaseDate.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture),
                    receipt.StoreName,
                    receipt.TotalAmount.ToString(Globalization.CultureInfo.InvariantCulture),
                    receipt.PaymentMethod,
                    receipt.Category
                })
            Next
            CsvWriter.WriteRows(outputPath, rows)
        End Sub
    End Module
End Namespace

Option Strict On

Imports VBSampleApp.Batch.Infrastructure
Imports System.Globalization

Namespace Csv
    Friend Module MonthlySummaryWriter
        Public Sub Write(outputPath As String, totals As IEnumerable(Of MonthlyTotal))
            Dim rows As New List(Of String()) From {
                New String() {"対象月", "支出合計"}
            }
            For Each total In totals
                rows.Add(New String() {
                    total.Month,
                    total.Amount.ToString(CultureInfo.InvariantCulture)
                })
            Next

            AtomicFileWriter.Write(outputPath, Sub(path) CsvWriter.WriteRows(path, rows))
        End Sub
    End Module
End Namespace

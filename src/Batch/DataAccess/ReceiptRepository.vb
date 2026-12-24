Option Strict On

Imports Microsoft.Data.SqlClient
Imports System.Data

Namespace DataAccess
    Friend NotInheritable Class ReceiptRepository
        Private ReadOnly _sqlServerAccess As SqlServerAccess

        Public Sub New(sqlServerAccess As SqlServerAccess)
            _sqlServerAccess = sqlServerAccess
        End Sub

        Public Sub SaveReceipts(transaction As SqlTransaction, records As IReadOnlyList(Of ReceiptRecord))
            Dim saveReceipt As String = SqlServerAccess.ReadSql("SaveReceipt")
            For Each record In records
                Dim receiptId As Guid = If(String.IsNullOrWhiteSpace(record.ReceiptId), Guid.NewGuid(), Guid.Parse(record.ReceiptId))
                Using command As New SqlCommand(saveReceipt, transaction.Connection, transaction)
                    command.Parameters.AddWithValue("@id", receiptId)
                    command.Parameters.Add("@date", SqlDbType.Date).Value = record.PurchaseDate
                    command.Parameters.AddWithValue("@store", record.StoreName)
                    command.Parameters.AddWithValue("@amount", record.TotalAmount)
                    command.Parameters.AddWithValue("@payment", record.PaymentMethod)
                    command.Parameters.AddWithValue("@category", record.Category)
                    command.ExecuteNonQuery()
                End Using
            Next
        End Sub

        Public Function GetMonthlyTotals() As List(Of MonthlyTotal)
            Dim totals As New List(Of MonthlyTotal)()
            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using command As SqlCommand = connection.CreateCommand()
                    command.CommandText = SqlServerAccess.ReadSql("MonthlyTotals")
                    Using reader As SqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            totals.Add(New MonthlyTotal With {
                                .Month = reader.GetString(0),
                                .Amount = reader.GetInt64(1)
                            })
                        End While
                    End Using
                End Using
            End Using
            Return totals
        End Function

        Public Function GetReceiptsForExport() As List(Of ReceiptRecord)
            Dim rows As New List(Of ReceiptRecord)()
            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using command As SqlCommand = connection.CreateCommand()
                    command.CommandText = SqlServerAccess.ReadSql("ExportReceipts")
                    Using reader As SqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            rows.Add(New ReceiptRecord With {
                                .ReceiptId = reader.GetGuid(0).ToString("D"),
                                .PurchaseDate = reader.GetDateTime(1),
                                .StoreName = reader.GetString(2),
                                .TotalAmount = reader.GetInt64(3),
                                .PaymentMethod = reader.GetString(4),
                                .Category = reader.GetString(5)
                            })
                        End While
                    End Using
                End Using
            End Using
            Return rows
        End Function
    End Class
End Namespace

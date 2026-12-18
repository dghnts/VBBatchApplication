Option Strict On

Imports System.Globalization
Imports System.Linq
Imports System.Configuration
Imports System.Data
Imports System.IO
Imports Microsoft.Data.SqlClient

Namespace VBSampleApp.Batch
    Friend NotInheritable Class MonthlyTotal
        Public Property Month As String
        Public Property Amount As Long
    End Class

    Friend NotInheritable Class ReceiptDatabase
        Private ReadOnly connectionString As String

        Private Shared Function ReadSql(name As String) As String
            Using stream = GetType(ReceiptDatabase).Assembly.GetManifestResourceStream("Sql." & name & ".sql")
                If stream Is Nothing Then Throw New InvalidOperationException("SQLが見つかりません: " & name)
                Using reader As New StreamReader(stream)
                    Return reader.ReadToEnd()
                End Using
            End Using
        End Function

        Public Sub New()
            connectionString = ConfigurationManager.ConnectionStrings("Receipts")?.ConnectionString
            If String.IsNullOrWhiteSpace(connectionString) Then
                Throw New ConfigurationErrorsException("Receipts の接続文字列がありません。")
            End If
        End Sub

        Public Sub Initialize()
            Dim builder As New SqlConnectionStringBuilder(connectionString)
            Dim databaseName = builder.InitialCatalog
            If String.IsNullOrWhiteSpace(databaseName) OrElse databaseName.Length > 128 OrElse
                {"master", "model", "msdb", "tempdb"}.Contains(databaseName, StringComparer.OrdinalIgnoreCase) Then
                Throw New ConfigurationErrorsException("専用のデータベース名を指定してください。")
            End If

            builder.InitialCatalog = "master"
            Using master As New SqlConnection(builder.ConnectionString)
                master.Open()
                Using command = master.CreateCommand()
                    command.CommandText = ReadSql("createDatabase")
                    command.Parameters.AddWithValue("@database", databaseName)
                    command.ExecuteNonQuery()
                End Using
            End Using

            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText = ReadSql("initialize")
                    command.ExecuteNonQuery()
                    command.CommandText = ReadSql("seedOption")
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Function GetOptions(optionType As String) As HashSet(Of String)
            Dim values As New HashSet(Of String)(StringComparer.Ordinal)
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText = ReadSql("getOptions")
                    command.Parameters.AddWithValue("@type", optionType)
                    Using reader = command.ExecuteReader()
                        While reader.Read()
                            values.Add(reader.GetString(0))
                        End While
                    End Using
                End Using
            End Using
            Return values
        End Function

        Public Function GetAllOptions() As Dictionary(Of String, List(Of String))
            Dim result As New Dictionary(Of String, List(Of String))(StringComparer.Ordinal)
            For Each key In {"PaymentMethod", "Category"}
                result.Add(key, GetOptions(key).OrderBy(Function(value) value, StringComparer.Ordinal).ToList())
            Next
            Return result
        End Function

        Public Function GetFileStatus(contentHash As String) As String
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText = ReadSql("getFileStatus")
                    command.Parameters.AddWithValue("@hash", contentHash)
                    Dim value = command.ExecuteScalar()
                    If value Is Nothing OrElse value Is DBNull.Value Then Return Nothing
                    Return Convert.ToString(value, CultureInfo.InvariantCulture)
                End Using
            End Using
        End Function

        Public Sub RecordFileStatus(contentHash As String,
                                    fileName As String,
                                    status As String,
                                    message As String)
            Using connection = OpenConnection()
                Using transaction = connection.BeginTransaction()
                    SaveStatus(transaction, contentHash, fileName, status, message)
                    transaction.Commit()
                End Using
            End Using
        End Sub

        Public Function ImportFile(contentHash As String,
                                   fileName As String,
                                   records As IReadOnlyList(Of ReceiptRecord)) As Integer
            Using connection = OpenConnection()
                Using transaction = connection.BeginTransaction()
                    ' 取込履歴はレシートと同じトランザクションで確定する。
                    If Not SaveStatus(transaction, contentHash, fileName, "Imported", String.Empty) Then
                        transaction.Rollback()
                        Return -1
                    End If

                    Dim saveReceipt = ReadSql("saveReceipt")
                    For Each record In records
                        Dim receiptId = If(String.IsNullOrWhiteSpace(record.ReceiptId), Guid.NewGuid(), Guid.Parse(record.ReceiptId))
                        Using command As New SqlCommand(saveReceipt, connection, transaction)
                            command.Parameters.AddWithValue("@id", receiptId)
                            command.Parameters.Add("@date", SqlDbType.Date).Value = record.PurchaseDate
                            command.Parameters.AddWithValue("@store", record.StoreName)
                            command.Parameters.AddWithValue("@amount", record.TotalAmount)
                            command.Parameters.AddWithValue("@payment", record.PaymentMethod)
                            command.Parameters.AddWithValue("@category", record.Category)
                            command.ExecuteNonQuery()
                        End Using
                    Next

                    transaction.Commit()
                    Return records.Count
                End Using
            End Using
        End Function

        Public Function GetMonthlyTotals() As List(Of MonthlyTotal)
            Dim totals As New List(Of MonthlyTotal)()
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText = ReadSql("monthlyTotals")
                    Using reader = command.ExecuteReader()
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
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText = ReadSql("exportReceipts")
                    Using reader = command.ExecuteReader()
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

        Private Function OpenConnection() As SqlConnection
            Dim connection As New SqlConnection(connectionString)
            Try
                connection.Open()
                Return connection
            Catch
                connection.Dispose()
                Throw
            End Try
        End Function

        Private Shared Function SaveStatus(transaction As SqlTransaction, contentHash As String,
                                           fileName As String, status As String, message As String) As Boolean
            Using command As New SqlCommand(ReadSql("saveStatus"), transaction.Connection, transaction)
                command.Parameters.AddWithValue("@hash", contentHash)
                command.Parameters.AddWithValue("@name", fileName)
                command.Parameters.AddWithValue("@status", status)
                command.Parameters.AddWithValue("@message", message)
                Return CBool(command.ExecuteScalar())
            End Using
        End Function
    End Class
End Namespace

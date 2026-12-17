Option Strict On

Imports System.Globalization
Imports System.Linq
Imports Microsoft.Data.Sqlite

Namespace VBSampleApp.Batch
    Friend NotInheritable Class MonthlyTotal
        Public Property Month As String
        Public Property Amount As Long
    End Class

    Friend NotInheritable Class ReceiptDatabase
        Private Shared ReadOnly PaymentMethodChoices As String() = {
            "現金", "クレジットカード", "デビットカード", "電子マネー", "QRコード決済", "商品券", "その他"
        }

        Private Shared ReadOnly CategoryChoices As String() = {
            "食費", "日用品", "医薬品", "衣料品", "その他"
        }

        Private ReadOnly connectionString As String

        Public Sub New(databasePath As String)
            Dim builder As New SqliteConnectionStringBuilder With {
                .DataSource = databasePath,
                .Mode = SqliteOpenMode.ReadWriteCreate
            }
            connectionString = builder.ToString()
        End Sub

        Public Sub Initialize()
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText =
                        "PRAGMA journal_mode = WAL;" &
                        "PRAGMA foreign_keys = ON;" &
                        "PRAGMA busy_timeout = 5000;" &
                        "CREATE TABLE IF NOT EXISTS Receipts (" &
                        "ReceiptId TEXT NOT NULL PRIMARY KEY," &
                        "PurchaseDate TEXT NOT NULL," &
                        "StoreName TEXT NOT NULL," &
                        "TotalAmount INTEGER NOT NULL," &
                        "PaymentMethod TEXT NOT NULL," &
                        "Category TEXT NOT NULL," &
                        "UpdatedUtc TEXT NOT NULL" &
                        ");" &
                        "CREATE INDEX IF NOT EXISTS IX_Receipts_PurchaseDate ON Receipts(PurchaseDate);" &
                        "CREATE TABLE IF NOT EXISTS ImportedFiles (" &
                        "ContentHash TEXT NOT NULL PRIMARY KEY," &
                        "FileName TEXT NOT NULL," &
                        "Status TEXT NOT NULL," &
                        "Message TEXT NOT NULL," &
                        "UpdatedUtc TEXT NOT NULL" &
                        ");" &
                        "CREATE TABLE IF NOT EXISTS ReceiptOptions (" &
                        "OptionType TEXT NOT NULL," &
                        "OptionValue TEXT NOT NULL," &
                        "SortOrder INTEGER NOT NULL," &
                        "PRIMARY KEY (OptionType, OptionValue)" &
                        ");"
                    command.ExecuteNonQuery()
                End Using
            End Using

            SeedOptions("PaymentMethod", PaymentMethodChoices)
            SeedOptions("Category", CategoryChoices)
        End Sub

        Public Function GetOptions(optionType As String) As HashSet(Of String)
            Dim values As New HashSet(Of String)(StringComparer.Ordinal)
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText =
                        "SELECT OptionValue FROM ReceiptOptions " &
                        "WHERE OptionType = $type ORDER BY SortOrder, OptionValue;"
                    command.Parameters.AddWithValue("$type", optionType)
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
                    command.CommandText = "SELECT Status FROM ImportedFiles WHERE ContentHash = $hash;"
                    command.Parameters.AddWithValue("$hash", contentHash)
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
                Using command = connection.CreateCommand()
                    command.CommandText =
                        "INSERT OR REPLACE INTO ImportedFiles(ContentHash, FileName, Status, Message, UpdatedUtc) " &
                        "VALUES($hash, $name, $status, $message, $updated);"
                    AddFileParameters(command, contentHash, fileName, status, message)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Function ImportFile(contentHash As String,
                                   fileName As String,
                                   records As IReadOnlyList(Of ReceiptRecord)) As Integer
            Using connection = OpenConnection()
                Using transaction = connection.BeginTransaction()
                    Using checkCommand = connection.CreateCommand()
                        checkCommand.Transaction = transaction
                        checkCommand.CommandText =
                            "SELECT Status FROM ImportedFiles WHERE ContentHash = $hash;"
                        checkCommand.Parameters.AddWithValue("$hash", contentHash)
                        Dim status = checkCommand.ExecuteScalar()
                        If status IsNot Nothing AndAlso
                           String.Equals(Convert.ToString(status, CultureInfo.InvariantCulture),
                                         "Imported", StringComparison.Ordinal) Then
                            transaction.Rollback()
                            Return -1
                        End If
                    End Using

                    For Each record In records
                        Dim receiptId = record.ReceiptId
                        If String.IsNullOrWhiteSpace(receiptId) Then
                            receiptId = Guid.NewGuid().ToString("D")
                        End If

                        Using command = connection.CreateCommand()
                            command.Transaction = transaction
                            command.CommandText =
                                "INSERT INTO Receipts(ReceiptId, PurchaseDate, StoreName, TotalAmount, PaymentMethod, Category, UpdatedUtc) " &
                                "VALUES($id, $date, $store, $amount, $payment, $category, $updated) " &
                                "ON CONFLICT(ReceiptId) DO UPDATE SET " &
                                "PurchaseDate = excluded.PurchaseDate, " &
                                "StoreName = excluded.StoreName, " &
                                "TotalAmount = excluded.TotalAmount, " &
                                "PaymentMethod = excluded.PaymentMethod, " &
                                "Category = excluded.Category, " &
                                "UpdatedUtc = excluded.UpdatedUtc;"
                            command.Parameters.AddWithValue("$id", receiptId)
                            command.Parameters.AddWithValue("$date", record.PurchaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                            command.Parameters.AddWithValue("$store", record.StoreName)
                            command.Parameters.AddWithValue("$amount", record.TotalAmount)
                            command.Parameters.AddWithValue("$payment", record.PaymentMethod)
                            command.Parameters.AddWithValue("$category", record.Category)
                            command.Parameters.AddWithValue("$updated", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture))
                            command.ExecuteNonQuery()
                        End Using
                    Next

                    Using fileCommand = connection.CreateCommand()
                        fileCommand.Transaction = transaction
                        fileCommand.CommandText =
                            "INSERT OR REPLACE INTO ImportedFiles(ContentHash, FileName, Status, Message, UpdatedUtc) " &
                            "VALUES($hash, $name, $status, $message, $updated);"
                        AddFileParameters(fileCommand, contentHash, fileName, "Imported", String.Empty)
                        fileCommand.ExecuteNonQuery()
                    End Using

                    transaction.Commit()
                    Return records.Count
                End Using
            End Using
        End Function

        Public Function GetMonthlyTotals() As List(Of MonthlyTotal)
            Dim totals As New List(Of MonthlyTotal)()
            Using connection = OpenConnection()
                Using command = connection.CreateCommand()
                    command.CommandText =
                        "SELECT substr(PurchaseDate, 1, 7) AS Month, SUM(TotalAmount) AS Total " &
                        "FROM Receipts GROUP BY substr(PurchaseDate, 1, 7) ORDER BY Month;"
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
                    command.CommandText =
                        "SELECT ReceiptId, PurchaseDate, StoreName, TotalAmount, PaymentMethod, Category " &
                        "FROM Receipts ORDER BY PurchaseDate, ReceiptId;"
                    Using reader = command.ExecuteReader()
                        While reader.Read()
                            rows.Add(New ReceiptRecord With {
                                .ReceiptId = reader.GetString(0),
                                .PurchaseDate = DateTime.ParseExact(reader.GetString(1), "yyyy-MM-dd", CultureInfo.InvariantCulture),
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

        Private Sub SeedOptions(optionType As String, values As IEnumerable(Of String))
            Using connection = OpenConnection()
                Using transaction = connection.BeginTransaction()
                    Dim sortOrder = 0
                    For Each value In values
                        Using command = connection.CreateCommand()
                            command.Transaction = transaction
                            command.CommandText =
                                "INSERT OR IGNORE INTO ReceiptOptions(OptionType, OptionValue, SortOrder) " &
                                "VALUES($type, $value, $sort);"
                            command.Parameters.AddWithValue("$type", optionType)
                            command.Parameters.AddWithValue("$value", value)
                            command.Parameters.AddWithValue("$sort", sortOrder)
                            command.ExecuteNonQuery()
                        End Using
                        sortOrder += 1
                    Next
                    transaction.Commit()
                End Using
            End Using
        End Sub

        Private Function OpenConnection() As SqliteConnection
            Dim connection As New SqliteConnection(connectionString)
            connection.Open()
            Using command = connection.CreateCommand()
                command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;"
                command.ExecuteNonQuery()
            End Using
            Return connection
        End Function

        Private Shared Sub AddFileParameters(command As SqliteCommand,
                                             contentHash As String,
                                             fileName As String,
                                             status As String,
                                             message As String)
            command.Parameters.AddWithValue("$hash", contentHash)
            command.Parameters.AddWithValue("$name", fileName)
            command.Parameters.AddWithValue("$status", status)
            command.Parameters.AddWithValue("$message", message)
            command.Parameters.AddWithValue("$updated", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture))
        End Sub
    End Class
End Namespace

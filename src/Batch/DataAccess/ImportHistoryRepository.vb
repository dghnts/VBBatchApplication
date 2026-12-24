Option Strict On

Imports Microsoft.Data.SqlClient
Imports System.Globalization

Namespace DataAccess
    Friend NotInheritable Class ImportHistoryRepository
        Private ReadOnly _sqlServerAccess As SqlServerAccess

        Public Sub New(sqlServerAccess As SqlServerAccess)
            _sqlServerAccess = sqlServerAccess
        End Sub

        Public Function GetFileStatus(contentHash As String) As String
            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using command As SqlCommand = connection.CreateCommand()
                    command.CommandText = SqlServerAccess.ReadSql("GetFileStatus")
                    command.Parameters.AddWithValue("@hash", contentHash)
                    Dim value As Object = command.ExecuteScalar()
                    If value Is Nothing OrElse value Is DBNull.Value Then Return Nothing
                    Return Convert.ToString(value, CultureInfo.InvariantCulture)
                End Using
            End Using
        End Function

        Public Sub RecordFileStatus(contentHash As String,
                                    fileName As String,
                                    status As String,
                                    message As String)
            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using transaction As SqlTransaction = connection.BeginTransaction()
                    Me.SaveStatus(transaction, contentHash, fileName, status, message)
                    transaction.Commit()
                End Using
            End Using
        End Sub

        Public Function SaveStatus(transaction As SqlTransaction, contentHash As String,
                                           fileName As String, status As String, message As String) As Boolean
            Using command As New SqlCommand(SqlServerAccess.ReadSql("SaveStatus"), transaction.Connection, transaction)
                command.Parameters.AddWithValue("@hash", contentHash)
                command.Parameters.AddWithValue("@name", fileName)
                command.Parameters.AddWithValue("@status", status)
                command.Parameters.AddWithValue("@message", message)
                Return CBool(command.ExecuteScalar())
            End Using
        End Function
    End Class
End Namespace

Option Strict On

Imports System.Configuration
Imports System.IO
Imports Microsoft.Data.SqlClient

Namespace DataAccess
    Friend NotInheritable Class SqlServerAccess
        Private ReadOnly _connectionString As String

        Public Sub New(connectionString As String)
            If String.IsNullOrWhiteSpace(connectionString) Then
                Throw New ConfigurationErrorsException("Receipts の接続文字列がありません。")
            End If
            _connectionString = connectionString
        End Sub

        Public Function OpenConnection() As SqlConnection
            Return Open(_connectionString)
        End Function

        Public Function OpenMasterConnection(ByRef databaseName As String) As SqlConnection
            Dim builder As New SqlConnectionStringBuilder(_connectionString)
            databaseName = builder.InitialCatalog
            If String.IsNullOrWhiteSpace(databaseName) OrElse databaseName.Length > 128 OrElse
                {"master", "model", "msdb", "tempdb"}.Contains(databaseName, StringComparer.OrdinalIgnoreCase) Then
                Throw New ConfigurationErrorsException("専用のデータベース名を指定してください。")
            End If

            builder.InitialCatalog = "master"
            Return Open(builder.ConnectionString)
        End Function

        Private Shared Function Open(connectionString As String) As SqlConnection
            Dim connection As New SqlConnection(connectionString)
            Try
                connection.Open()
                Return connection
            Catch
                connection.Dispose()
                Throw
            End Try
        End Function

        Public Shared Function ReadSql(name As String) As String
            Using stream As Stream = GetType(SqlServerAccess).Assembly.GetManifestResourceStream("Sql." & name & ".sql")
                If stream Is Nothing Then Throw New InvalidOperationException("SQLが見つかりません: " & name)
                Using reader As New StreamReader(stream)
                    Return reader.ReadToEnd()
                End Using
            End Using
        End Function
    End Class
End Namespace

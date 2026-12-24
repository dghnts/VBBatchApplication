Option Strict On

Imports Microsoft.Data.SqlClient

Namespace DataAccess
    Friend NotInheritable Class DatabaseInitializer
        Private ReadOnly _sqlServerAccess As SqlServerAccess

        Public Sub New(sqlServerAccess As SqlServerAccess)
            _sqlServerAccess = sqlServerAccess
        End Sub

        Public Sub Initialize()
            Dim databaseName As String = Nothing
            Using master As SqlConnection = _sqlServerAccess.OpenMasterConnection(databaseName)
                Using command As SqlCommand = master.CreateCommand()
                    command.CommandText = SqlServerAccess.ReadSql("CreateDatabase")
                    command.Parameters.AddWithValue("@database", databaseName)
                    command.ExecuteNonQuery()
                End Using
            End Using

            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using command As SqlCommand = connection.CreateCommand()
                    command.CommandText = SqlServerAccess.ReadSql("Initialize")
                    command.ExecuteNonQuery()
                    command.CommandText = SqlServerAccess.ReadSql("SeedOption")
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub
    End Class
End Namespace

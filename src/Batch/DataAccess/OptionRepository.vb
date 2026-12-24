Option Strict On

Imports Microsoft.Data.SqlClient

Namespace DataAccess
    Friend NotInheritable Class OptionRepository
        Private ReadOnly _sqlServerAccess As SqlServerAccess

        Public Sub New(sqlServerAccess As SqlServerAccess)
            _sqlServerAccess = sqlServerAccess
        End Sub

        Public Function GetOptions(optionType As String) As HashSet(Of String)
            Dim values As New HashSet(Of String)(StringComparer.Ordinal)
            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using command As SqlCommand = connection.CreateCommand()
                    command.CommandText = SqlServerAccess.ReadSql("GetOptions")
                    command.Parameters.AddWithValue("@type", optionType)
                    Using reader As SqlDataReader = command.ExecuteReader()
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
                result.Add(key, Me.GetOptions(key).OrderBy(Function(value) value, StringComparer.Ordinal).ToList())
            Next
            Return result
        End Function
    End Class
End Namespace

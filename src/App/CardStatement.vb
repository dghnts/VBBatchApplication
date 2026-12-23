Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic.FileIO

Friend NotInheritable Class CardStatement
    Public ReadOnly Property UsageDate As Date
    Public ReadOnly Property Merchant As String
    Public ReadOnly Property UsageAmount As Long
    Public ReadOnly Property DebitDate As Date
    Public ReadOnly Property DebitAmount As Long

    Private Sub New(usageDate As Date, merchant As String, usageAmount As Long,
                    debitDate As Date, debitAmount As Long)
        Me.UsageDate = usageDate
        Me.Merchant = merchant
        Me.UsageAmount = usageAmount
        Me.DebitDate = debitDate
        Me.DebitAmount = debitAmount
    End Sub

    Public Shared Function ReadCsv(path As String) As List(Of CardStatement)
        Dim requiredColumns As String() = {"利用日", "利用先", "利用金額", "引き落とし予定日", "引き落とし金額"}
        Dim statements As New List(Of CardStatement)

        Using reader As New StreamReader(path, New UTF8Encoding(True, True), False)
            Using parser As New TextFieldParser(reader)
                parser.SetDelimiters(",")
                parser.HasFieldsEnclosedInQuotes = True

                Try
                    Dim headers As String() = If(parser.ReadFields(), Array.Empty(Of String)())
                    Dim indexes(requiredColumns.Length - 1) As Integer
                    For i = 0 To requiredColumns.Length - 1
                        Dim column As String = requiredColumns(i)
                        indexes(i) = Array.IndexOf(headers, column)
                        If indexes(i) < 0 Then
                            Throw New InvalidDataException($"必須列「{column}」がありません。")
                        End If
                        If indexes(i) <> Array.LastIndexOf(headers, column) Then
                            Throw New InvalidDataException($"列「{column}」が重複しています。")
                        End If
                    Next

                    While Not parser.EndOfData
                        Dim lineNumber As Long = parser.LineNumber
                        Dim fields As String() = parser.ReadFields()
                        If fields.Length <> headers.Length Then
                            Throw New InvalidDataException($"{lineNumber} 行目の列数が見出しと一致しません。")
                        End If

                        Dim merchant As String = fields(indexes(1))
                        If String.IsNullOrWhiteSpace(merchant) Then
                            Throw New InvalidDataException($"{lineNumber} 行目の利用先が空欄です。")
                        End If

                        statements.Add(New CardStatement(
                            ReadDate(fields(indexes(0)), requiredColumns(0), lineNumber),
                            merchant,
                            ReadAmount(fields(indexes(2)), requiredColumns(2), lineNumber),
                            ReadDate(fields(indexes(3)), requiredColumns(3), lineNumber),
                            ReadAmount(fields(indexes(4)), requiredColumns(4), lineNumber)))
                    End While
                Catch ex As MalformedLineException
                    Throw New InvalidDataException($"{ex.LineNumber} 行目のCSV形式が正しくありません。", ex)
                End Try
            End Using
        End Using

        Return statements
    End Function

    Private Shared Function ReadDate(value As String, column As String, lineNumber As Long) As Date
        Dim result As Date
        If Not Date.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                  DateTimeStyles.None, result) Then
            Throw New InvalidDataException($"{lineNumber} 行目の「{column}」を yyyy-MM-dd 形式で指定してください。")
        End If
        Return result
    End Function

    Private Shared Function ReadAmount(value As String, column As String, lineNumber As Long) As Long
        Dim result As Long
        If Not Long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, result) Then
            Throw New InvalidDataException($"{lineNumber} 行目の「{column}」を円単位の整数で指定してください。")
        End If
        Return result
    End Function
End Class
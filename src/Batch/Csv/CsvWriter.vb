Option Strict On

Imports System.IO
Imports System.Text

Namespace Csv
    Friend Module CsvWriter
        Public Sub WriteRows(path As String, rows As IEnumerable(Of String()))
            Dim directory As String = System.IO.Path.GetDirectoryName(path)
            If Not String.IsNullOrEmpty(directory) Then System.IO.Directory.CreateDirectory(directory)

            Using writer As New StreamWriter(path, False, New UTF8Encoding(True))
                For Each row In rows
                    writer.WriteLine(String.Join(",", row.Select(Function(value) Escape(value))))
                Next
            End Using
        End Sub

        Private Function Escape(value As String) As String
            If value Is Nothing Then Return String.Empty
            ' 値にカンマ、ダブルクォート、改行が含まれていない場合はそのまま返す
            If value.IndexOfAny({","c, """"c, ChrW(13), ChrW(10)}) < 0 Then Return value
            Return """" & value.Replace("""", """""") & """"
        End Function
    End Module
End Namespace

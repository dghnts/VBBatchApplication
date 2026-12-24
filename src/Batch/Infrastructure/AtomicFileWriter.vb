Option Strict On

Imports System.IO

Namespace Infrastructure
    Friend Module AtomicFileWriter
        Public Sub Write(outputPath As String, writeFile As Action(Of String))
            Dim temporaryPath As String = outputPath & "." & Guid.NewGuid().ToString("N") & ".tmp"
            Try
                writeFile(temporaryPath)
                If File.Exists(outputPath) Then
                    File.Replace(temporaryPath, outputPath, Nothing)
                Else
                    File.Move(temporaryPath, outputPath)
                End If
            Finally
                If File.Exists(temporaryPath) Then File.Delete(temporaryPath)
            End Try
        End Sub
    End Module
End Namespace

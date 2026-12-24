Option Strict On

Imports System.IO
Imports System.Globalization
Imports System.Security.Cryptography

Namespace Infrastructure
    Friend Module InputFileOperations
        Public Function GetInputFiles(inputDirectory As String) As String()
            Return Directory.GetFiles(inputDirectory, "*.csv").
                OrderBy(Function(path) System.IO.Path.GetFileName(path), StringComparer.OrdinalIgnoreCase).
                ToArray()
        End Function

        Public Function ComputeSha256(path As String) As String
            Using stream As New FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using sha As SHA256 = SHA256.Create()
                    Return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", String.Empty).ToLowerInvariant()
                End Using
            End Using
        End Function

        Public Sub MoveToProcessed(inputPath As String, processedDirectory As String)
            Dim fileName As String = Path.GetFileName(inputPath)
            Dim targetPath As String = Path.Combine(processedDirectory, fileName)
            If File.Exists(targetPath) Then
                Dim name As String = Path.GetFileNameWithoutExtension(fileName)
                Dim extension As String = Path.GetExtension(fileName)
                targetPath = Path.Combine(
                    processedDirectory,
                    name & "-" & DateTime.UtcNow.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) & extension)
            End If
            File.Move(inputPath, targetPath)
        End Sub
    End Module
End Namespace

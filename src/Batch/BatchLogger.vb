Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text

Namespace VBSampleApp.Batch
    Friend NotInheritable Class BatchLogger
        Implements IDisposable

        Private ReadOnly writer As StreamWriter

        Public Sub New(logDirectory As String)

            RemoveExpiredLogs(logDirectory)
            Dim logPath = Path.Combine(logDirectory, "batch-" & DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".log")
            writer = New StreamWriter(logPath, True, New UTF8Encoding(True)) With {
                .AutoFlush = True
            }
        End Sub

        Public Sub Information(message As String)
            Write("INFO", message)
        End Sub

        Public Sub Warning(message As String)
            Write("WARN", message)
        End Sub

        Public Sub [Error](message As String)
            Write("ERROR", message)
        End Sub

        Private Sub Write(level As String, message As String)
            Dim safeMessage = If(message, String.Empty).
                Replace(ControlChars.Cr, " ").
                Replace(ControlChars.Lf, " ")
            Dim line = $"{DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)} [{level}] {safeMessage}"
            writer.WriteLine(line)
            Console.WriteLine(line)
        End Sub

        Private Shared Sub RemoveExpiredLogs(logDirectory As String)
            Dim cutoff = DateTime.UtcNow.AddMonths(-6)
            For Each path In Directory.GetFiles(logDirectory, "batch-*.log")
                If File.GetLastWriteTimeUtc(path) < cutoff Then File.Delete(path)
            Next
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            writer.Dispose()
        End Sub
    End Class
End Namespace

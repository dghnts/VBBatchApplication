Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text

Namespace Infrastructure
    Friend NotInheritable Class BatchLogger
        Implements IDisposable

        Private ReadOnly _writer As StreamWriter

        Public Sub New(logDirectory As String)
            RemoveExpiredLogs(logDirectory)
            Dim logPath As String = Path.Combine(logDirectory, "batch-" & DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".log")
            _writer = New StreamWriter(logPath, True, New UTF8Encoding(True)) With {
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
            Dim safeMessage As String = If(message, String.Empty).
                Replace(ControlChars.Cr, " ").
                Replace(ControlChars.Lf, " ")
            Dim line As String = $"{DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)} [{level}] {safeMessage}"
            _writer.WriteLine(line)
            Console.WriteLine(line)
        End Sub

        Private Shared Sub RemoveExpiredLogs(logDirectory As String)
            Dim cutoff As DateTime = DateTime.UtcNow.AddMonths(-6)
            For Each path In Directory.GetFiles(logDirectory, "batch-*.log")
                If File.GetLastWriteTimeUtc(path) < cutoff Then File.Delete(path)
            Next
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            _writer.Dispose()
        End Sub
    End Class
End Namespace

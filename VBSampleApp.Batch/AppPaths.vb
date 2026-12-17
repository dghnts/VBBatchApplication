Option Strict On

Imports System.IO

Namespace VBSampleApp.Batch
    Friend NotInheritable Class AppPaths
        Public ReadOnly Property RootDirectory As String
        Public ReadOnly Property DataDirectory As String
        Public ReadOnly Property InputDirectory As String
        Public ReadOnly Property ProcessedDirectory As String
        Public ReadOnly Property OutputDirectory As String
        Public ReadOnly Property LogDirectory As String
        Public ReadOnly Property DatabasePath As String
        Public ReadOnly Property SummaryPath As String
        Public ReadOnly Property TemplatePath As String

        Private Sub New(rootDirectory As String)
            RootDirectory = rootDirectory
            DataDirectory = Path.Combine(rootDirectory, "Data")
            InputDirectory = Path.Combine(rootDirectory, "Input")
            ProcessedDirectory = Path.Combine(rootDirectory, "Processed")
            OutputDirectory = Path.Combine(rootDirectory, "Output")
            LogDirectory = Path.Combine(rootDirectory, "Logs")
            DatabasePath = Path.Combine(DataDirectory, "receipts.db")
            SummaryPath = Path.Combine(OutputDirectory, "monthly_summary.csv")
            TemplatePath = Path.Combine(rootDirectory, "receipt-template.csv")
        End Sub

        Public Shared Function CreateDefault() As AppPaths
            Dim localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            If String.IsNullOrWhiteSpace(localAppData) Then
                Throw New InvalidOperationException("ローカルアプリケーションデータの保存先を取得できません。")
            End If

            Return New AppPaths(Path.Combine(localAppData, "VBSampleApp"))
        End Function

        Public Sub EnsureDirectories()
            Directory.CreateDirectory(DataDirectory)
            Directory.CreateDirectory(InputDirectory)
            Directory.CreateDirectory(ProcessedDirectory)
            Directory.CreateDirectory(OutputDirectory)
            Directory.CreateDirectory(LogDirectory)
        End Sub
    End Class
End Namespace

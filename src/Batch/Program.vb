Option Strict On

Imports System.Configuration
Imports System.IO
Imports VBSampleApp.Batch.Csv
Imports VBSampleApp.Batch.Services
Imports VBSampleApp.Batch.Infrastructure
Imports VBSampleApp.Batch.DataAccess

Friend Module Program
    Public Function Main(args As String()) As Integer
        Try
            Dim command As String = If(args.Length = 0, "--run", args(0).ToLowerInvariant())
            If Not ValidArguments(command, args) Then
                Console.Error.WriteLine("引数が正しくありません。--help を指定してください。")
                Return 2
            End If
            Select Case command
                Case "--help", "-h", "/?"
                    WriteHelp()
                    Return 0
                Case "--create-template"
                    Dim paths As AppPaths = AppPaths.CreateDefault()
                    paths.EnsureDirectories()
                    If Not File.Exists(paths.TemplatePath) Then ReceiptWriter.WriteTemplate(paths.TemplatePath)
                    Console.WriteLine(paths.TemplatePath)
                    Return 0
                Case Else
                    Return Execute(command, args)
            End Select
        Catch ex As Exception
            Console.Error.WriteLine("実行に失敗しました: " & ex.GetBaseException().Message)
            Return 1
        End Try
    End Function

    Private Function ValidArguments(command As String, args As String()) As Boolean
        Select Case command
            Case "--export-corrections"
                Return args.Length = 2 AndAlso Not String.IsNullOrWhiteSpace(args(1))
            Case "--help", "-h", "/?", "--run", "--create-template", "--show-options"
                Return args.Length <= 1
            Case Else
                Return False
        End Select
    End Function

    Private Function Execute(command As String, args As String()) As Integer
        Dim database As New SqlServerAccess(ConfigurationManager.ConnectionStrings("Receipts")?.ConnectionString)
        Dim initializer As New DatabaseInitializer(database)
        Dim receipts As New ReceiptRepository(database)
        Dim options As New OptionRepository(database)
        If command = "--run" Then
            Dim history As New ImportHistoryRepository(database)
            Dim importer As New ReceiptImportService(database, history, receipts)
            Dim files As New ReceiptFileService(history, options, importer)
            Return New BatchRunner(AppPaths.CreateDefault(), initializer, files, receipts).Run()
        End If

        initializer.Initialize()
        If command = "--show-options" Then
            For Each item In options.GetAllOptions()
                Console.WriteLine(item.Key & ": " & String.Join(", ", item.Value))
            Next
        Else
            Dim outputPath As String = Path.GetFullPath(args(1))
            ReceiptWriter.WriteCorrections(outputPath, receipts.GetReceiptsForExport())
            Console.WriteLine(outputPath)
        End If
        Return 0
    End Function

    Private Sub WriteHelp()
        Console.WriteLine("VBSampleApp.Batch")
        Console.WriteLine("  --run                         入力CSVを処理して月別集計を出力")
        Console.WriteLine("  --create-template             CSVテンプレートを作成")
        Console.WriteLine("  --show-options                支払方法・費目の選択肢を表示")
        Console.WriteLine("  --export-corrections <path>   DB内のレシートをID付きCSVへ出力")
        Console.WriteLine("  --help                        このヘルプを表示")
    End Sub
End Module

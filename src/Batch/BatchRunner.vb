Option Strict On

Imports System.IO
Imports VBSampleApp.Batch.Csv
Imports VBSampleApp.Batch.Services
Imports VBSampleApp.Batch.Infrastructure
Imports VBSampleApp.Batch.DataAccess

Friend NotInheritable Class BatchRunner
    Private ReadOnly _paths As AppPaths
    Private ReadOnly _initializer As DatabaseInitializer
    Private ReadOnly _files As ReceiptFileService
    Private ReadOnly _receipts As ReceiptRepository

    Public Sub New(paths As AppPaths, initializer As DatabaseInitializer,
                   files As ReceiptFileService, receipts As ReceiptRepository)
        _paths = paths
        _initializer = initializer
        _files = files
        _receipts = receipts
    End Sub

    Public Function Run() As Integer
        _paths.EnsureDirectories()
        Using logger As New BatchLogger(_paths.LogDirectory)
            Try
                _initializer.Initialize()
                If Not File.Exists(_paths.TemplatePath) Then ReceiptWriter.WriteTemplate(_paths.TemplatePath)
                logger.Information("バッチ処理を開始しました。")
                Dim failed As Boolean = False
                For Each inputPath As String In InputFileOperations.GetInputFiles(_paths.InputDirectory)
                    Select Case _files.ProcessFile(inputPath, _paths.ProcessedDirectory, logger)
                        Case FileProcessStatus.ValidationError
                            failed = True
                        Case FileProcessStatus.SystemError
                            failed = True
                            Exit For
                    End Select
                Next

                ' 途中で中断した場合も、確定済みのデータから集計を更新する。
                MonthlySummaryWriter.Write(_paths.SummaryPath, _receipts.GetMonthlyTotals())
                If failed Then
                    logger.Error("入力ファイルの処理に失敗したため、バッチ処理を失敗として終了します。")
                    Return 1
                End If
                logger.Information("バッチ処理が正常に完了しました。")
                Return 0
            Catch ex As Exception
                logger.Error($"バッチ処理を継続できません: {ex.Message}")
                Return 1
            End Try
        End Using
    End Function
End Class

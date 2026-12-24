Option Strict On

Imports System.IO
Imports VBSampleApp.Batch.DataAccess
Imports VBSampleApp.Batch.Csv
Imports VBSampleApp.Batch.Infrastructure

Namespace Services
    Friend NotInheritable Class ReceiptFileService
        Private ReadOnly _history As ImportHistoryRepository
        Private ReadOnly _options As OptionRepository
        Private ReadOnly _importer As ReceiptImportService

        Public Sub New(history As ImportHistoryRepository, options As OptionRepository, importer As ReceiptImportService)
            _history = history
            _options = options
            _importer = importer
        End Sub

        Public Function ProcessFile(inputPath As String, processedDirectory As String, logger As BatchLogger) As FileProcessStatus
            Dim fileName As String = Path.GetFileName(inputPath)
            Try
                Dim hash As String = InputFileOperations.ComputeSha256(inputPath)
                Dim status As String = _history.GetFileStatus(hash)
                If String.Equals(status, "Invalid", StringComparison.Ordinal) Then
                    logger.Warning($"未修正の形式エラーが残っています: {fileName}")
                    Return FileProcessStatus.ValidationError
                End If

                Dim result As FileProcessStatus = FileProcessStatus.AlreadyImported
                If Not String.Equals(status, "Imported", StringComparison.Ordinal) Then
                    result = Me.Import(inputPath, hash, logger)
                    If result = FileProcessStatus.ValidationError Then Return result
                End If

                ' DB 確定後の移動失敗では履歴を変更しない。
                If result = FileProcessStatus.AlreadyImported Then
                    logger.Warning($"取込済みのため再登録を省略します: {fileName}")
                End If
                InputFileOperations.MoveToProcessed(inputPath, processedDirectory)
                Return result
            Catch ex As Exception
                logger.Error($"ファイル「{fileName}」の処理に失敗しました: {ex.Message}")
                Return FileProcessStatus.SystemError
            End Try
        End Function

        Private Function Import(inputPath As String, hash As String, logger As BatchLogger) As FileProcessStatus
            Dim fileName As String = Path.GetFileName(inputPath)
            Dim records As IReadOnlyList(Of ReceiptRecord)
            Try
                records = ReceiptReader.Read(inputPath, _options.GetOptions("PaymentMethod"), _options.GetOptions("Category"))
                If Not _importer.TryImport(hash, fileName, records) Then Return FileProcessStatus.AlreadyImported
            Catch ex As ReceiptValidationException
                logger.Error($"ファイル「{fileName}」の形式エラー: {ex.Message}")
                _history.RecordFileStatus(hash, fileName, "Invalid", ex.Message)
                Return FileProcessStatus.ValidationError
            Catch ex As Exception
                Try
                    _history.RecordFileStatus(hash, fileName, "SystemFailure", "検証またはDB登録中のシステムエラー")
                Catch statusException As Exception
                    logger.Error($"システムエラー状態を記録できません: {statusException.Message}")
                End Try
                Throw
            End Try

            logger.Information($"ファイルを取り込みました: {fileName}（{records.Count} 件）")
            Return FileProcessStatus.Imported
        End Function
    End Class
End Namespace

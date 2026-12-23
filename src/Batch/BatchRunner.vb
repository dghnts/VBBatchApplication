Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Security.Cryptography

Namespace VBSampleApp.Batch
    Friend NotInheritable Class BatchRunner
        Private ReadOnly paths As AppPaths

        ' パスクラスの初期化(パスの設定)
        Public Sub New(paths As AppPaths)
            Me.paths = paths
        End Sub

        Public Function Run() As Integer
            ' パスのディレクトリを作成する
            paths.EnsureDirectories()

            ' logの出力
            Using logger As New BatchLogger(paths.LogDirectory)
                Dim validationFailure = False
                Dim systemFailure = False
                Dim database As New ReceiptDatabase()

                ' 出力を開始
                Try
                    database.Initialize()
                    If Not File.Exists(paths.TemplatePath) Then ReceiptCsv.WriteTemplate(paths.TemplatePath)

                    logger.Information("バッチ処理を開始しました。")
                    Dim inputFiles = Directory.GetFiles(paths.InputDirectory, "*.csv").
                        OrderBy(Function(path) System.IO.Path.GetFileName(path), StringComparer.OrdinalIgnoreCase).
                        ToArray()

                    For Each inputPath In inputFiles
                        ' ファイル名を取得
                        Dim fileName = Path.GetFileName(inputPath)
                        Dim contentHash As String
                        ' ファイルのハッシュ値を計算する
                        Try
                            contentHash = ComputeSha256(inputPath)
                        Catch ex As Exception
                            logger.Error($"ファイル「{fileName}」の読込に失敗しました: {ex.Message}")
                            systemFailure = True
                            Exit For
                        End Try

                        Dim existingStatus As String
                        ' ファイルの取り込み状況を確認する
                        Try
                            existingStatus = database.GetFileStatus(contentHash)
                        Catch ex As Exception
                            logger.Error($"ファイル「{fileName}」の取込状態を確認できません: {ex.Message}")
                            systemFailure = True
                            Exit For
                        End Try

                        ' ファイルの取り込み状況に応じて処理を分ける
                        If String.Equals(existingStatus, "Imported", StringComparison.Ordinal) Then
                            Try
                                MoveToProcessed(inputPath, paths.ProcessedDirectory)
                                logger.Warning($"取込済みと同じ内容のファイルを再取込せず、処理済みに移動しました: {fileName}")
                            Catch ex As Exception
                                logger.Error($"取込済みファイル「{fileName}」を処理済みに移動できません: {ex.Message}")
                                systemFailure = True
                                Exit For
                            End Try
                            Continue For
                        End If

                        ' 前回の形式エラーが未修正の場合は処理を省略する
                        If String.Equals(existingStatus, "Invalid", StringComparison.Ordinal) Then
                            validationFailure = True
                            logger.Warning($"前回の形式エラーが未修正のため処理を省略しました: {fileName}")
                            Continue For
                        End If

                        Dim receiptFile As ReceiptFile
                        ' CSVファイルを読み込む
                        Try
                            receiptFile = ReceiptCsv.Read(
                                inputPath,
                                database.GetOptions("PaymentMethod"),
                                database.GetOptions("Category"))
                        Catch ex As ReceiptValidationException
                            Try
                                database.RecordFileStatus(contentHash, fileName, "Invalid", ex.Message)
                            Catch statusException As Exception
                                logger.Error($"ファイル「{fileName}」の形式エラー状態を記録できません: {statusException.Message}")
                                systemFailure = True
                                Exit For
                            End Try

                            validationFailure = True
                            logger.Error($"ファイル「{fileName}」を取り込めません: {ex.Message}")
                            Continue For
                        Catch ex As Exception
                            logger.Error($"ファイル「{fileName}」の検証中にシステムエラーが発生しました: {ex.Message}")
                            Try
                                database.RecordFileStatus(contentHash, fileName, "SystemFailure", "検証中のシステムエラー")
                            Catch statusException As Exception
                                logger.Error($"システムエラー状態を記録できません: {statusException.Message}")
                            End Try
                            systemFailure = True
                            Exit For
                        End Try

                        Dim databaseCommitted = False
                        ' CSVファイルをデータベースに取り込む
                        Try
                            Dim importedCount = database.ImportFile(contentHash, fileName, receiptFile.Records)
                            If importedCount < 0 Then
                                logger.Warning($"取込済みと判定されたファイルを再取込しませんでした: {fileName}")
                                MoveToProcessed(inputPath, paths.ProcessedDirectory)
                                Continue For
                            End If

                            databaseCommitted = True
                            MoveToProcessed(inputPath, paths.ProcessedDirectory)
                            logger.Information($"ファイルを取り込みました: {fileName}（{importedCount.ToString(CultureInfo.InvariantCulture)} 件）")
                        Catch ex As Exception
                            If Not databaseCommitted Then
                                Try
                                    database.RecordFileStatus(contentHash, fileName, "SystemFailure", "DB登録または処理中のシステムエラー")
                                Catch statusException As Exception
                                    logger.Error($"システムエラー状態を記録できません: {statusException.Message}")
                                End Try
                            End If
                            logger.Error($"ファイル「{fileName}」の処理に失敗しました: {ex.Message}")
                            systemFailure = True
                            Exit For
                        End Try
                    Next

                    ' 集計CSVを出力する
                    Try
                        WriteMonthlySummary(database, paths.SummaryPath)
                    Catch ex As Exception
                        logger.Error($"集計CSVを出力できません: {ex.Message}")
                        systemFailure = True
                    End Try

                    ' システムエラーの確認
                    If systemFailure Then
                        logger.Error("システムエラーによりバッチ処理を失敗として終了します。")
                        Return 1
                    End If

                    ' 形式エラーの確認
                    If validationFailure Then
                        logger.Error("形式エラーが残っているため、バッチ処理を失敗として終了します。")
                        Return 1
                    End If

                    ' バッチ処理の正常終了
                    logger.Information("バッチ処理が正常に完了しました。")
                    Return 0
                Catch ex As Exception
                    ' バッチ処理の継続ができないシステムエラーが発生した場合
                    logger.Error($"バッチ処理を継続できません: {ex.Message}")
                    Return 1
                End Try
            End Using
        End Function

        Private Shared Function ComputeSha256(path As String) As String
            Using stream As New FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using sha = SHA256.Create()
                    Return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", String.Empty).ToLowerInvariant()
                End Using
            End Using
        End Function

        Private Shared Sub MoveToProcessed(inputPath As String, processedDirectory As String)
            Dim fileName = Path.GetFileName(inputPath)
            Dim targetPath = Path.Combine(processedDirectory, fileName)
            If File.Exists(targetPath) Then
                Dim name = Path.GetFileNameWithoutExtension(fileName)
                Dim extension = Path.GetExtension(fileName)
                targetPath = Path.Combine(
                    processedDirectory,
                    name & "-" & DateTime.UtcNow.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) & extension)
            End If
            File.Move(inputPath, targetPath)
        End Sub

        Private Shared Sub WriteMonthlySummary(database As ReceiptDatabase, outputPath As String)
            Dim rows As New List(Of String()) From {
                New String() {"対象月", "支出合計"}
            }
            For Each total In database.GetMonthlyTotals()
                rows.Add(New String() {
                    total.Month,
                    total.Amount.ToString(CultureInfo.InvariantCulture)
                })
            Next

            Dim temporaryPath = outputPath & "." & Guid.NewGuid().ToString("N") & ".tmp"
            Try
                ReceiptCsv.WriteRows(temporaryPath, rows)
                If File.Exists(outputPath) Then
                    File.Replace(temporaryPath, outputPath, Nothing)
                Else
                    File.Move(temporaryPath, outputPath)
                End If
            Finally
                If File.Exists(temporaryPath) Then File.Delete(temporaryPath)
            End Try
        End Sub
    End Class
End Namespace

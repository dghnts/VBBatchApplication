Option Strict On

Imports System
Imports System.IO
Imports System.Linq
Imports System.Text

Namespace VBSampleApp.Batch
    Friend Module Program
        Public Function Main(args As String()) As Integer
            Try
                SQLitePCL.Batteries_V2.Init()
                Dim paths = AppPaths.CreateDefault()
                paths.EnsureDirectories()

                If args.Length = 0 OrElse String.Equals(args(0), "--run", StringComparison.OrdinalIgnoreCase) Then
                    Return New BatchRunner(paths).Run()
                End If

                Dim database As New ReceiptDatabase(paths.DatabasePath)
                database.Initialize()

                Select Case args(0).ToLowerInvariant()
                    Case "--create-template"
                        If Not File.Exists(paths.TemplatePath) Then ReceiptCsv.WriteTemplate(paths.TemplatePath)
                        Console.WriteLine(paths.TemplatePath)
                        Return 0

                    Case "--show-options"
                        For Each item In database.GetAllOptions()
                            Console.WriteLine(item.Key & ": " & String.Join(", ", item.Value))
                        Next
                        Return 0

                    Case "--export-corrections"
                        If args.Length <> 2 OrElse String.IsNullOrWhiteSpace(args(1)) Then
                            Console.Error.WriteLine("使用方法: VBSampleApp.Batch.exe --export-corrections <出力CSVパス>")
                            Return 2
                        End If
                        ExportCorrections(database, Path.GetFullPath(args(1)))
                        Return 0

                    Case "--help", "-h", "/?"
                        WriteHelp()
                        Return 0

                    Case Else
                        Console.Error.WriteLine("不明な引数です。--help を指定してください。")
                        Return 2
                End Select
            Catch ex As Exception
                Console.Error.WriteLine("実行に失敗しました: " & ex.GetBaseException().Message)
                Return 1
            End Try
        End Function

        Private Sub ExportCorrections(database As ReceiptDatabase, outputPath As String)
            Dim rows As New List(Of String()) From {
                New String() {"レシートID", "購入日", "店舗名", "合計金額", "支払方法", "費目"}
            }
            For Each receipt In database.GetReceiptsForExport()
                rows.Add(New String() {
                    receipt.ReceiptId,
                    receipt.PurchaseDate.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture),
                    receipt.StoreName,
                    receipt.TotalAmount.ToString(Globalization.CultureInfo.InvariantCulture),
                    receipt.PaymentMethod,
                    receipt.Category
                })
            Next
            ReceiptCsv.WriteRows(outputPath, rows)
            Console.WriteLine(outputPath)
        End Sub

        Private Sub WriteHelp()
            Console.WriteLine("VBSampleApp.Batch")
            Console.WriteLine("  --run                         入力CSVを処理して月別集計を出力")
            Console.WriteLine("  --create-template             CSVテンプレートを作成")
            Console.WriteLine("  --show-options                支払方法・費目の選択肢を表示")
            Console.WriteLine("  --export-corrections <path>   DB内のレシートをID付きCSVへ出力")
            Console.WriteLine("  --help                        このヘルプを表示")
        End Sub
    End Module
End Namespace

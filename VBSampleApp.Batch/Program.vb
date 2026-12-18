Option Strict On

Imports System
Imports System.IO
Imports System.Linq
Imports System.Text

Namespace VBSampleApp.Batch
    Friend Module Program
        Public Function Main(args As String()) As Integer
            Try
                'データ保存パスの初期化'
                Dim paths = AppPaths.CreateDefault()
                'ディレクトリが存在しない場合は作成する'
                paths.EnsureDirectories()

                'コマンドライン引数が指定されていない場合、または "--run(大小文字無視)" が指定された場合はバッチ処理を実行する'
                If args.Length = 0 OrElse String.Equals(args(0), "--run", StringComparison.OrdinalIgnoreCase) Then
                    Return New BatchRunner(paths).Run()
                End If

                Dim database As New ReceiptDatabase()
                database.Initialize()

                'コマンドライン引数に応じて処理を分ける'
                Select Case args(0).ToLowerInvariant()
                        'テンプレートを作成する'
                    Case "--create-template"
                        'テンプレートが存在しない場合のみ作成する'
                        If Not File.Exists(paths.TemplatePath) Then ReceiptCsv.WriteTemplate(paths.TemplatePath)
                        Console.WriteLine(paths.TemplatePath)
                        Return 0

                        '支払方法・費目の選択肢を表示する'
                    Case "--show-options"
                        '選択肢を表示する'
                        For Each item In database.GetAllOptions()
                            Console.WriteLine(item.Key & ": " & String.Join(", ", item.Value))
                        Next
                        Return 0

                        'DB内のレシートをID付きCSVへ出力する'
                    Case "--export-corrections"
                        '出力CSVパスが指定されていない場合はエラーとする'
                        If args.Length <> 2 OrElse String.IsNullOrWhiteSpace(args(1)) Then
                            Console.Error.WriteLine("使用方法: VBSampleApp.Batch.exe --export-corrections <出力CSVパス>")
                            Return 2
                        End If
                        'データベース内のレシートをCSVへ出力する'
                        ExportCorrections(database, Path.GetFullPath(args(1)))
                        Return 0

                        'ヘルプを表示する'
                    Case "--help", "-h", "/?"
                        WriteHelp()
                        Return 0

                        '不明な引数'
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
            'データベースのレシートを取得してCSVに書き込む'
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

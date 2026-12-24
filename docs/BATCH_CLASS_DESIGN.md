# レシート取込バッチのクラス設計書

対象は [src/Batch](../src/Batch)。以下は再編後の実装に対応する。App と Scheduler の検討はバッチ完成後に行う。業務要件は[作業計画書](BATCH_EUC_WORK_PLAN.md)、命名と依存関係の原則は[本体規約](CODING_STYLE.md)に従う。

## 設計方針

[Batch.vbproj](../src/Batch/Batch.vbproj) の直下に責務ごとのフォルダーを置く。Batch は単独でビルド・実行できる構成を維持する。プロジェクト間の関係と保留事項は[全体設計](ARCHITECTURE.md)を参照する。

| 配置 | 判断基準 |
|---|---|
| Models | CSV と DB の間で受け渡すレシートや月別集計のデータ |
| DataAccess | DB の初期化、接続の生成、埋め込み SQL の読込・実行、DB の行とモデルの変換 |
| Sql | SQL Server で実行する SQL ファイル |
| Csv | 入出力の列定義、CSV の構文、行番号、ファイル内の重複、入力不備の通知、出力書式 |
| Services | レシート項目の検証・型変換、ファイル単位の処理、取込トランザクションの制御 |
| Infrastructure | パス、入力ファイルの列挙・並べ替え、ハッシュ計算、ファイル移動・置換、ログの具体的な操作 |

Models は他の業務フォルダーに依存せず、Services の ReceiptValidator はファイルや DB に直接アクセスしない。Csv と DataAccess は Models の型を使い、互いを呼び出さない。両者の連携は Program または Services が担う。例えば訂正用出力では、Program が ReceiptRepository から取得した明細を ReceiptWriter に渡す。依存方向はコードレビューで確認する。

## 1. 再編前の処理と移行先

| 再編前の処理 | 分割後の担当 |
|---|---|
| ReceiptCsv.Read、ParseRecord | ReceiptReader が行を解析し、ReceiptValidator が項目を検証・変換する |
| ReceiptCsv.ExpectedHeaders、Program.ExportCorrections のヘッダー | ReceiptSchema に集約し、読込・テンプレート・訂正用出力で共有する |
| ReceiptCsv.WriteTemplate、Program.ExportCorrections の行生成 | ReceiptWriter |
| ReceiptCsv.WriteRows、Escape | CsvWriter |
| ReceiptDatabase.Initialize、OpenConnection、ReadSql | DatabaseInitializer が初期化を担当し、SqlServerAccess が接続と SQL 読込を担当する |
| ReceiptDatabase.GetOptions、GetAllOptions | OptionRepository |
| ReceiptDatabase.GetFileStatus、RecordFileStatus、SaveStatus | ImportHistoryRepository が履歴を照会・更新し、単独記録と取込中の更新でトランザクションの所有者を分ける |
| ReceiptDatabase.GetMonthlyTotals、GetReceiptsForExport | ReceiptRepository が購入月別集計と訂正用明細を取得する |
| ReceiptDatabase.ImportFile | ReceiptImportService がトランザクションを制御し、履歴と明細を各Repositoryに渡す |
| BatchRunner.Run のファイル単位の処理 | ReceiptFileService |
| BatchRunner.Run の入力ファイル列挙・並べ替え、ComputeSha256、MoveToProcessed | InputFileOperations |
| BatchRunner.WriteMonthlySummary | MonthlySummaryWriter が行を組み立て、AtomicFileWriter が出力先を置き換える |

## 2. 配置と責務

表の配置は `src/Batch` からの相対パス。クラスごとに同名の `.vb` ファイルを作成する。ルート名前空間は `VBSampleApp.Batch`。例えば `Csv/ReceiptReader.vb` は `Namespace Csv` を宣言し、完全修飾名は `VBSampleApp.Batch.Csv.ReceiptReader` となる。

### 実行制御と取込手順

| 配置 | クラス | 責務 |
|---|---|---|
| 直下 | Program | 引数の検証、依存する実装の生成、コマンドの振り分け、結果表示、終了コードの返却 |
| 直下 | BatchRunner | 初期化、取得した一覧に沿った処理の指示、継続・中断、月別集計出力の指示、終了判定 |
| Services | ReceiptFileService | 1ファイルの履歴照会、読込、登録依頼、移動、エラー記録、処理結果の返却 |
| Services | ReceiptImportService | 取込履歴とレシート更新のトランザクション管理 |

### モデル・入力検証・CSV

CSV 関連の6クラスはすべて `Csv` 直下に配置し、`Namespace Csv` を宣言する。

| 配置 | クラス | 責務 |
|---|---|---|
| Models | ReceiptRecord | CSVとDBで共有するレシート1件 |
| Models | MonthlyTotal | DB取得と月別集計出力で共有する対象月と合計額 |
| Csv | ReceiptSchema | 6列の列名、順序、列数の基準 |
| Csv | ReceiptReader | BOM・CSV構文・ヘッダー・列数を確認し、同一ファイル内で正規化後のID重複を検出 |
| Csv | ReceiptWriter | WriteTemplate でヘッダーのみ、WriteCorrections でヘッダーとID付き訂正行を生成 |
| Csv | CsvWriter | WriteRows で渡された行を順に出力。UTF-8 BOM、カンマ区切り、引用符のエスケープ、行末改行を担当 |
| Csv | MonthlySummaryWriter | 月別集計結果から「対象月」「支出合計」の2列を生成し、共通の出力処理を呼ぶ |
| Services | ReceiptValidator | IDの正規化、購入日・店舗名・合計金額・支払方法・費目の検証と型変換 |
| Csv | ReceiptValidationException | ReceiptReader が項目の検証結果に行番号と項目名を添えて入力不備を通知する |

`Services/ReceiptValidator.vb` は `Namespace Services` を宣言する。検証は ID と残りの項目に分ける。ReceiptValidator は空欄の ID と正規化した ID を区別し、ReceiptReader が重複を確認した後で残りの項目を検証する。基準日と有効な支払方法・費目は呼び出し側から渡す。ReceiptValidator は検証に失敗した項目と理由を返し、CSV の行番号やファイル名を扱わない。

### レシート CSV の読込結果

`ReceiptFile` は廃止し、`ReceiptReader.Read` は検証済みの明細を入力順に `IReadOnlyList(Of ReceiptRecord)` で返す。正常に読み終えて明細が0件の場合は空の一覧を返す。入力不備があれば `ReceiptValidationException` を送出し、途中まで読み込んだ明細は返さない。

`ReceiptFileService` はファイル単位の処理を引き続き担当し、読込成功時に一覧をそのまま `ReceiptImportService` に渡す。ファイル名と内容ハッシュは一覧とは別に渡す。

### データベースと外部入出力

| 配置 | クラス | 責務 |
|---|---|---|
| DataAccess | DatabaseInitializer | DB・テーブルの初期化 |
| DataAccess | SqlServerAccess | 対象 DB と master への接続を開き、埋め込み SQL を読み込む |
| DataAccess | ReceiptRepository | レシートの登録・更新、訂正用データ取得、購入月別集計 |
| DataAccess | ImportHistoryRepository | 内容ハッシュによる履歴照会、取込状態の登録・更新 |
| DataAccess | OptionRepository | 支払方法・費目の取得 |
| Infrastructure | AppPaths | ルートからのパス生成、必要なディレクトリの作成 |
| Infrastructure | InputFileOperations | 入力 CSV の列挙・並べ替え、内容の SHA-256 計算、処理済みフォルダーへの移動 |
| Infrastructure | AtomicFileWriter | 一時パスの準備、書き込み成功後の移動・置換、残った一時ファイルの削除 |
| Infrastructure | BatchLogger | ログの書式、出力、保存期間管理、リソース解放 |

### 入力ファイルの操作

`Infrastructure/InputFileOperations.vb` に次の3つの操作をまとめる。

| メソッド | 呼び出し元 | 動作 |
|---|---|---|
| GetInputFiles | BatchRunner | 入力フォルダー直下の `*.csv` を取得し、ファイル名を `StringComparer.OrdinalIgnoreCase` で昇順に並べたパス一覧を返す |
| ComputeSha256 | ReceiptFileService | ファイル内容の SHA-256 を区切りなしの小文字16進数で返す |
| MoveToProcessed | ReceiptFileService | 処理済みフォルダーに移動する。同名ファイルがあれば拡張子の前に UTC の日時を付け、既存ファイルを上書きしない |

履歴に基づく取込判断と移動のタイミングは ReceiptFileService が決める。出力ファイルの置換と一時ファイルの後片付けは AtomicFileWriter が担当する。

### SQL と接続の管理

DB 関連の5クラスは `src/Batch/DataAccess` 直下に置き、各ファイルで `Namespace DataAccess` を宣言する。例えば ReceiptRepository の完全修飾名は `VBSampleApp.Batch.DataAccess.ReceiptRepository` となる。

- SQL ファイルは現行の [Sql](../src/Batch/Sql) に置く。Batch.vbproj の埋め込み対象 `Sql\*.sql` と論理名 `Sql.%(Filename)%(Extension)` を維持する。`SqlServerAccess.ReadSql` は自身のアセンブリから指定された SQL を読み込み、文字列で返す。
- 接続設定 `Receipts` は DB を使うコマンドでのみ読み込む。Program が接続設定を SqlServerAccess に渡す。通常は `OpenConnection` で対象 DB に接続し、DatabaseInitializer が DB を作成するときだけ `OpenMasterConnection` で master に接続する。接続は呼び出し側が解放する。
- 単独の照会・履歴記録は Repository が接続を開いて解放する。取込中は ReceiptImportService が接続とトランザクションを所有し、Repository は渡された接続を閉じず、確定も行わない。

## 3. 処理の流れと失敗時の扱い

### コマンドとCSVの境界

- `Program` は引数を先に判定する。ヘルプ、引数エラー、テンプレート作成にはDB接続を要求しない。これは現行の初期化順を変更するため、DBが利用できない場合の動作も確認する。
- `--create-template` では Program、通常実行では BatchRunner が既存テンプレートの有無を確認する。既存なら作成を省略する。WriteTemplate 自体は直接呼ぶと上書きする。
- 訂正用出力では取得した明細を ReceiptWriter に渡す。IDを保持し、購入日は `yyyy-MM-dd`、金額は桁区切りのない整数で出力する。CSVの読み書きで列定義を共有し、汎用化は書き込みに限定する。
- ReceiptReader は行ごとに[入力検証規約](INPUT_VALIDATION.md)の順序で検証する。ID検証の直後に重複を判定し、空のIDは重複対象から除く。購入日の基準日は外部から渡せるようにする。最初の不備で中断し、部分結果を返さない。

### ファイル単位の取込

1. BatchRunner は InputFileOperations.GetInputFiles が返した順に ReceiptFileService を呼ぶ。サービスは InputFileOperations.ComputeSha256 で得た内容ハッシュから履歴を照会する。
2. 取込済みなら再登録せず移動する。未修正の形式エラーは再読込を省略する。内容が変わったファイルは新しいハッシュで判定する。
3. 処理対象なら選択肢を取得してCSVを読み込む。入力不備は履歴に `Invalid` を記録して入力ファイルを残す。履歴記録自体の失敗はシステム障害として扱う。
4. ReceiptImportService は接続とトランザクションを開始し、同じ接続・トランザクションを両Repositoryに渡す。履歴更新時にも取込済みか確認する。競合で登録済みなら更新を取り消し、再登録を省略する。
5. 新規IDの発行または既存IDによる訂正を行い、履歴と全明細を一括で確定する。確定前の失敗はロールバックする。各Repositoryが個別に確定することは避ける。
6. 確定後にファイルを移動する。移動失敗時も取込済み履歴を保持し、次回は再登録せず移動を再試行する。

検証中または登録確定前のシステム障害では、進行中のトランザクションがあればロールバックし、別のトランザクションで `SystemFailure` の記録を試みる。履歴記録にも失敗した場合は元の障害と記録失敗をログに残す。確定後の移動失敗で `Imported` を上書きしない。

### バッチ全体の判定

ReceiptFileService が返す `FileProcessStatus` はファイル処理の結果を表す。DBに保存する状態とは区別する。

| 結果 | 意味 | 後続ファイル | 終了判定への影響 |
|---|---|---|---|
| Imported | 登録・移動に成功 | 継続 | 正常 |
| AlreadyImported | 取込済みのため登録を省略し移動に成功 | 継続 | 正常 |
| ValidationError | 入力不備または未修正の形式エラー | 継続 | 異常 |
| SystemError | 読込・DB操作・移動などのシステム障害 | 中断 | 異常 |

BatchRunner は先行ファイルの異常を保持する。現行どおり、入力ループ終了後はシステム障害で中断した場合もDBから月別集計の出力を試みる。出力失敗を含め異常があれば終了コード1、正常なら0を返す。引数エラーは Program が2を返す。

月別集計では AtomicFileWriter が出力先と同じディレクトリに一時パスを用意し、CsvWriter が書き込みを終えてから既存ファイルを置換する。新規なら移動する。書き込み失敗時は既存の集計を維持し、一時ファイルを後片付けする。

## 4. 差し替えとテストの境界

Program で必要な実装を組み立て、コンストラクターから渡す。以下は導入候補であり、呼び出し側のテストで必要性を確認する。採用する場合は実装と同じフォルダーに配置する。

| 候補 | 差し替えて確認すること |
|---|---|
| IReceiptFileService | ファイルごとの結果に応じた継続、中断、終了判定 |
| IReceiptImportService | DB登録の成功、競合、失敗に応じたファイル処理 |
| IReceiptRepository、IImportHistoryRepository、IOptionRepository | 明細、履歴、選択肢の取得結果や更新失敗 |
| IInputFileOperations、IBatchLogger | 列挙・ハッシュ計算・移動の各失敗時の中断、移動失敗後の再実行とログ内容 |

実際のロールバックと同時取込時の整合性はDBを使った結合テストで確認する。CSVとファイル操作はテスト専用ディレクトリで検証する。InputFileOperations は対象ファイルの抽出と順序、同一内容でのハッシュ一致、同名ファイル移動時の既存データ保持を確認する。

## 5. 移行手順（実施済み）

| 順序 | 変更内容 | 確認項目 |
|---|---|---|
| 1 | ReceiptRecord、MonthlyTotal を Models に移し、参照側の Imports を更新する | Batch のビルド、既存の読込テスト、フォルダーと名前空間の一致 |
| 2 | ReceiptCsv を Csv の ReceiptReader と Services の ReceiptValidator に分け、ReceiptValidationException を Csv 直下に移し、ReceiptFile を廃止する | 最初に通知するエラー、ID の重複判定順、日付境界、行番号、部分結果を返さないこと |
| 3 | 列定義と出力処理を分ける | テンプレートと訂正用 CSV の列順、引用符、BOM、既存ファイルの扱い |
| 4 | ReceiptDatabase からDatabaseInitializer、SqlServerAccess、照会・更新を担う3つの Repository を DataAccess に切り出し、Services に ReceiptImportService を抽出する | 全 SQL の読込、初期化、登録・訂正、競合、ロールバック、集計結果 |
| 5 | BatchRunner から入力ファイル操作を InputFileOperations に、ファイル単位の判断を ReceiptFileService に移し、Program を整理する | 移動失敗後の再実行、後続ファイルの継続・中断、集計出力、終了コード |

手順2では、BatchRunner と読込テスト、共通の検証メソッドを同じ変更で一覧型に切り替える。`result.Records.Count` は `result.Count`、`result.Records(i)` は `result(i)` に変更する。旧入口を残す場合も戻り値を揃え、参照がなくなった時点で `ReceiptFile.vb` を削除する。0件・1件・複数件の件数、入力順、全項目の検証を維持する。

[読込テスト](ReceiptReader.Read.Tests.md)と実装を ReceiptReader.Read に統一し、旧入口を削除した。DB 初期化順と障害時の挙動は[結合テスト](../tests/Integration/Test-Batch.ps1)で確認する。

## 6. 未決定事項と移行時の注意

- 読込テストの ID は [テスト規約](TEST_CODING_STYLE.md)に従って RR_RE を付け、仕様書・データ・判定規則・コードを合わせた。
- Services の ReceiptImportService.TryImport は確定時に True（0件を含む）、競合で省略した場合に False を返す。取込件数は呼び出し側が一覧の Count から得る。ファイル単位の結果は Services の FileProcessStatus 列挙型で表す。
- CSV出力仕様は「出力データが0行の場合」から確認を再開する。テンプレート・訂正用CSVへの AtomicFileWriter 適用範囲もその際に決める。

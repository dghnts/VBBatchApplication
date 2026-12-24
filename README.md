# VBSampleApp

VB.NET の Windows Forms アプリと、レシートCSVを取り込むコンソールバッチで構成されるプロジェクトです。既存のフォームアプリはカード明細を扱い、バッチはレシートをSQL Server 2025 LocalDBへ登録して購入月別の集計CSVを出力します。

## ディレクトリ構成

- `src/App` は画面アプリ、`src/Batch` はレシート取込バッチです。
- `tests/Unit` は単体テスト、`tests/Integration` は結合テストの配置先です。
- コーディング規約は[本体コード](docs/CODING_STYLE.md)、[入力検証](docs/INPUT_VALIDATION.md)、[単体テスト](docs/TEST_CODING_STYLE.md)を参照してください。
- `docs` に[全体設計](docs/ARCHITECTURE.md)、[バッチのクラス設計書](docs/BATCH_CLASS_DESIGN.md)、[作業計画書（要件・残作業）](docs/BATCH_EUC_WORK_PLAN.md)、[作業ログ（変更履歴・テスト結果）](docs/WORK_LOG.md)、[画面アプリ用のサンプルCSV](docs/sample-card-statement.csv)があります。

バッチは `src/Batch` 直下に `Models`、`Services`、`DataAccess`、`Csv`、`Infrastructure`、`Sql` の6フォルダーを置いています。現行コードと移行先の対応は[クラス設計書](docs/BATCH_CLASS_DESIGN.md)で確認できます。

App のジョブ管理画面への変更と独自の Scheduler の検討は Batch 完成後に行います。

## 必要な環境

- Windows
- .NET Framework 4.8.1 Developer Pack
- .NET SDK
- SQL Server 2025 Express LocalDB（MSSQLLocalDB インスタンス）

バッチの初回ビルドではNuGetパッケージの復元が必要です。

## ビルド

リポジトリのルートで実行します。

```powershell
dotnet restore .\VBSampleApp.slnx
dotnet build .\VBSampleApp.slnx -c Release
```

既存のフォームアプリは `.\src\App\bin\Release\VBSampleApp.exe` から起動できます。バッチのヘルプは次のコマンドで表示します。

```powershell
dotnet run --project .\src\Batch\Batch.vbproj -- --help
```

## バッチの使い方

接続先は [App.config](src/Batch/App.config) の `Receipts` で指定します。既定は Windows 認証の `(localdb)\MSSQLLocalDB`、DB名は `VBSampleAppReceipts` です。初回に `--show-options` を実行すると、入力CSVを処理せずにDB・テーブル・選択肢を作成し、接続を確認できます。タスク スケジューラでも同じWindowsユーザーを指定してください。

[Sql](src/Batch/Sql/) 内の `.sql` はビルド時にEXEへ埋め込まれます。変更後は再ビルドしてください。既存のSQLiteファイルは自動移行されません。旧データがある場合は、集計CSVを上書きする `--run` の前にデータと取込履歴を移行してください。

CSVとログの作業フォルダーは `%LOCALAPPDATA%\VBSampleApp\` の下に作成されます。

| 用途 | 保存先 |
|---|---|
| 取込CSV | `Input\` |
| 正常処理したCSV | `Processed\` |
| 月別集計CSV | `Output\monthly_summary.csv` |
| 実行ログ | `Logs\` |
| 入力テンプレート | `receipt-template.csv` |

利用可能なコマンド:

```powershell
# 入力CSVを処理し、月別集計を出力
dotnet run --project .\src\Batch\Batch.vbproj -- --run

# テンプレートを作成（既存ファイルは上書きしない）
dotnet run --project .\src\Batch\Batch.vbproj -- --create-template

# 支払方法・費目の現在の選択肢を表示
dotnet run --project .\src\Batch\Batch.vbproj -- --show-options

# 訂正用に、登録済みレシートをID付きCSVへ出力
dotnet run --project .\src\Batch\Batch.vbproj -- --export-corrections .\receipts-for-correction.csv
```

引数を省略して起動した場合も `--run` と同じ処理を行います。初期選択肢は支払方法が「現金、クレジットカード、デビットカード、電子マネー、QRコード決済、商品券、その他」、費目が「食費、日用品、医薬品、衣料品、その他」です。これらの値は初回実装の初期値であり、選択肢を編集する画面はありません。

## 入力CSV

UTF-8 BOM付きCSVを使用します。ヘッダーは次の6列です。

```csv
レシートID,購入日,店舗名,合計金額,支払方法,費目
,2026-12-17,サンプルスーパー,2480,現金,食費
```

新しいレシートではIDを空欄にします。購入日は `yyyy-MM-dd`、金額は税込の円単位整数で、返金は負数にします。支払方法と費目は空欄にできますが、入力する場合は `--show-options` に表示される選択肢と一致させてください。訂正時は `--export-corrections` で出力したIDを維持して再取込すると、同じレシートが更新されます。

入力ファイルの内容はSHA-256で判定します。同一内容を再投入しても二重登録しません。形式エラーのファイルは `Input\` に残り、同じ内容のままでは再処理されません。修正後は次回実行で再検証されます。形式エラーがあっても他のファイルは処理し、バッチ全体は終了コード `1` で失敗を返します。ログには処理結果とエラー理由を記録し、レシート行の内容は記録しません。ログは6か月を超えると削除されます。

不正なUTF-8バイト列による復号失敗は、現行バッチではシステム障害として後続ファイルの処理を中断します。

### レシートCSVの入力ルール（2026-12-18 決定）

ヘッダーのみのCSVと0円のレシートも有効です。購入日は処理日当日まで、店舗名は1～100文字で入力してください。店舗名の前後の半角・全角スペースと改行は使用できません。途中のスペースは保持されます。訂正用IDは前後に空白のないハイフン付き36文字のGUIDとし、全桁ゼロや同一CSV内の重複は不可です。英字の大小は区別しません。

空白文字だけのIDは暫定的に空欄として扱います。[読込条件](docs/BATCH_EUC_WORK_PLAN.md)・[単体テスト仕様書](docs/ReceiptReader.Read.Tests.md)・[デシジョンテーブル](docs/ReceiptReader.Read.Decisions.md)を参照してください。

## 単体テストの実行

リポジトリのルートで次のコマンドを実行します。

```powershell
dotnet test .\tests\Unit\UnitTests.vbproj -c Release
```

レシート読込の各ケースの入力例は[テストデータ集](docs/ReceiptReader.Read.Data.md)で確認できます。

[VB unit tests](.github/workflows/unit-tests.yml) は、プルリクエストの作成・更新・再オープン時と、`src/Batch/`、`tests/Unit/`、ワークフロー自身を変更するプッシュ時に、Windows 上で上記の単体テストを実行します。GitHub の Actions 画面から手動でも実行できます。

## バッチの結合テスト

Windows で PowerShell 7、.NET SDK、SQL Server LocalDB（MSSQLLocalDB）、sqlcmd が使える状態で、リポジトリのルートから次を実行します。

    pwsh -File ./tests/Integration/Test-Batch.ps1

一時コピーの保存先をテスト用に変更してビルドし、専用 DB を作成します。DB 設定なしのコマンド、取込と訂正、重複防止、障害時のロールバック、移動の再試行、並行実行、集計ファイルの保護を確認します。終了時に専用 DB と一時フォルダーを削除します。

## 単体テストの作成とコード整形

テストの追加・変更時は[テストコーディング規約](docs/TEST_CODING_STYLE.md)を参照してください。テストIDの採番、入力データの作成、正常系・異常系の検証方法を実例付きでまとめています。

PowerShell 7 と .NET SDK を使用し、リポジトリのルートから実行します。

```powershell
# 手元のコードを整形する
pwsh -File ./scripts/Format-Tests.ps1

# ソースを変更せずに検査する
pwsh -File ./scripts/Format-Tests.ps1 -Check
```

`tests/Unit` 配下の手書きの VB ファイルを対象に、`.editorconfig` に沿った空白の整形と、単独行のコメント記号直後の半角空白を1文字にそろえます。
コメントと空行の判定には SDK 付属の Roslyn を使います。XML ドキュメントコメント、行末コメント、文字列の内容はコメント整形の対象外です。

- 連続する空行は1行にまとめ、隣り合うメソッドは1行空けます。
- 属性と宣言の間、メソッド宣言の直後、`End Sub`・`End Function` の直前には空行を置きません。
- 「実行」「検証」「実行・検証」の工程コメントの前を1行空けます。「テストデータの準備」を含む工程コメントと直後の処理は続けて記述します。

独自の空行ルールはスクリプトと CI で適用します。Visual Studio の保存時クリーンアップではこのスクリプトは起動しません。

[GitHub Actions](.github/workflows/test-format.yml) ではプルリクエストと対象ファイルのプッシュ時に `-Check` を実行します。違反や実行エラーがあれば終了コードが非ゼロになります。指摘された場合は手元で整形し、差分を確認してください。

## VB リンター

.NET SDK 10 以降を使用します。Visual Studio のビルドまたはリビルドで [VbLint](docs/CODING_STYLE.md#68-vblint-の検査範囲) が実行されます。エラーはビルドを停止し、警告は改善候補として表示されます。リポジトリのルートで以下を実行すると、バッチとテストの検査、単体テスト、リンター自体の動作確認ができます。

```powershell
dotnet test tests/Unit/UnitTests.vbproj -c Release
pwsh -File scripts/Test-VbLint.ps1
```

画面アプリは Visual Studio の開発者 PowerShell で `msbuild src/App/App.vbproj /t:Rebuild /p:Configuration=Release` を実行します。

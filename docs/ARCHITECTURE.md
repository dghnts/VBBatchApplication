# アプリケーション全体設計

2026-12-24 更新。現在の開発対象はレシート取込バッチ。既存の Batch プロジェクト内で責務ごとにクラスを分け、単独でビルド・実行できる構成を維持する。

## 1. 現行構成

[ソリューション](../VBSampleApp.slnx) は .NET Framework 4.8.1 を対象とする。App と Batch は独立した実行プログラムで、相互に参照しない。

| プロジェクト | 役割 | 参照先と入出力 |
|---|---|---|
| [App](../src/App/App.vbproj) | Windows Forms でカード明細を表示する | カード明細 CSV を読み、利用月と引き落とし予定月を別々に集計する |
| [Batch](../src/Batch/Batch.vbproj) | レシートの取込・訂正・購入月別集計を実行する | レシート CSV、SQL Server LocalDB、集計 CSV、ログを扱う |
| [UnitTests](../tests/Unit/UnitTests.vbproj) | MSTest でバッチを検証する | Batch を参照し、現在は主に ReceiptCsv.Read を検証する |

App のカード明細は Batch の集計に含めない。両者は必須列、空白の扱い、日付の制約が異なるため、CSV 読込処理は各アプリで管理する。

## 2. Batch の再編方針

Core・Data の独立プロジェクトや中間フォルダーは設けない。以下は再編後の配置であり、現行の [ReceiptCsv](../src/Batch/ReceiptCsv.vb) と [ReceiptDatabase](../src/Batch/ReceiptDatabase.vb) は段階的に分割する。クラス単位の移行先と作業順は[バッチのクラス設計書](BATCH_CLASS_DESIGN.md)で管理する。

| src/Batch からの相対位置 | 担当 |
|---|---|
| 直下の Program、BatchRunner | 引数、依存する実装の組み立て、バッチ全体の進行と終了コード |
| Services | 項目の検証・型変換、ファイル単位の処理、取込トランザクションの制御 |
| Models | レシートと集計結果の型 |
| Csv | レシートの読込、入力不備の通知、テンプレート・訂正用・月別集計 CSV の出力 |
| DataAccess | SqlServerAccess が接続と SQL 読込、DatabaseInitializer が初期化、3つの Repository が照会・更新を担当する |
| Sql | 実行ファイルに埋め込む SQL ファイルを現行の場所に保持する |
| Infrastructure | InputFileOperations による入力ファイルの列挙・並べ替え、ハッシュ計算、移動。ほかにパス管理、出力ファイルの置換、ログ |

ReceiptReader.Read は検証済みの明細を入力順に `IReadOnlyList(Of ReceiptRecord)` で返す。ReceiptFileService がこの一覧を ReceiptImportService に渡す。Csv と DataAccess は互いを呼び出さない。Services の ReceiptValidator には基準日と選択肢を渡し、ファイルや DB に接続せずに検証できるようにする。

## 3. 再編後の取込と再実行

1. Batch が内容ハッシュで履歴を照会する。取込済みなら DB への再登録を省略し、ファイル移動を再試行する。
2. 読込対象なら OptionRepository から選択肢を取得し、ReceiptReader と ReceiptValidator で検証する。入力不備は履歴に記録し、入力ファイルを残す。履歴の記録失敗はシステム障害として扱う。
3. `ReceiptImportService` が `SqlServerAccess.OpenConnection` で接続を開き、1ファイル分のトランザクションを開始する。履歴と明細の両 Repository に同じ接続とトランザクションを渡す。
4. 履歴更新時に取込済みか再確認する。競合時は更新を取り消し、二重登録を防ぐ。新規明細には ID を発行し、訂正明細は既存の ID を保持する。
5. 履歴と全明細の更新が成功した時点で一括確定する。確定前の失敗はロールバックする。各 Repository は個別に確定しない。
6. 確定後に Batch がファイルを移動する。移動失敗時も取込済み履歴を保持し、次回実行で手順1から再開する。

## 4. 移行時の確認

- [既存の読込テスト](ReceiptCsv.Read.Tests.md)で、入力条件と最初に通知するエラーを確認する。ID の移行は[テスト規約](TEST_CODING_STYLE.md)に従う。
- DB の結合テストでは登録・訂正・同時取込・ロールバックを確認する。ファイル操作では確定後の移動失敗と再実行、集計出力失敗時の既存ファイル保持を確認する。
- 現在の [Program](../src/Batch/Program.vb) はテンプレート作成前にも DB を初期化する。DB が不要なコマンドの初期化を省く変更は、クラス移動と分けて検証する。

## 5. 運用と保留事項

定期実行には Windows のタスク スケジューラを使う計画で、登録状況と運用条件は[作業計画書](BATCH_EUC_WORK_PLAN.md)で管理する。

App のジョブ管理画面への変更、独自の Scheduler の導入、共通ライブラリの要否は Batch 完成後に検討する。今回の再編では既存のカード明細画面を維持する。

# テストコーディング規約

制定日 2026-12-23

[`tests/Unit`](../tests/Unit) 配下の VB.NET・MSTest による単体テストに適用する。以下では[クラス分割後](BATCH_CLASS_DESIGN.md)の `ReceiptReader.Read` を例に、テストの追加から検証までの手順を示す。CSVの列構成やエラー条件は対象機能の仕様に従う。

## 1. テストを追加する前に

1. [デシジョンテーブル](ReceiptReader.Read.Decisions.md)で確認する判定規則を特定する。既存ケースと入力・操作・期待結果が同じ場合は、既存ケースに確認項目を追加できるか検討する。
2. [テスト仕様書](ReceiptReader.Read.Tests.md)に目的、入力条件、期待結果、検証項目を記載する。複数行の入力では、どの行で何が起きるかを明記する。
3. [テストデータ仕様書](ReceiptReader.Read.Data.md)に再現可能な入力例と個別の準備手順を記載する。正常時は件数、順序、各項目の値を示す。
4. テストコードを追加し、仕様書のリンク、実装メソッド名、判定規則との対応を確認する。

## 2. 配置と命名

テスト対象ごとにフォルダーを作り、共通処理を `Common`、カテゴリー別のテストを `TestCases` に配置する。

| 配置例 | 役割 |
|---|---|
| [Common/Constants.vb](../tests/Unit/ReceiptReader/Common/Constants.vb) | 基準値、テスト用GUID、ファイル名などの定数 |
| [Common/Setup.vb](../tests/Unit/ReceiptReader/Common/Setup.vb) | メンバー変数、テストごとの初期化と後片付け |
| [Common/Helpers.vb](../tests/Unit/ReceiptReader/Common/Helpers.vb) | データ生成と検証の共通メソッド |
| [TestCases/Amount.vb](../tests/Unit/ReceiptReader/TestCases/Amount.vb) | 合計金額の入力条件と期待結果 |

現行の読込テストでは共通クラスを `Partial Public MustInherit Class ReceiptReaderTestBase` として分割する。各テストクラスはこれを継承し、クラスに `TestClass` と `TestCategory`、各テストメソッドに `TestMethod` を付ける。

### 2.1 テストIDの採番

テストIDは `クラス識別子_メソッド識別子_分類コード連番` とする。例えば `RR_RE_F01` は、`ReceiptReader.Read` のファイル分類の1件目を表す。

| 部分 | 例 | 規則 |
|---|---|---|
| 処理識別子 | `RR_RE` | テスト対象のクラス識別子とメソッド識別子を `_` で区切る |
| 分類コード | `F`、`DV` | テスト観点を表す半角英大文字。異なる処理で同じ分類コードを使用できる |
| 連番 | `01` | 処理・分類ごとに01から始める2桁の数字。類似ケースを連続して採番する |

各識別子は2文字固定とする。クラス名とメソッド名をそれぞれ PascalCase の単語に分け、同じ規則で半角英大文字2文字を生成する。

- 1単語の場合は先頭2文字を使う。例として `Read` は `RE`、`Run` は `RU` となる。
- 2単語以上の場合は先頭2単語の頭文字を使う。例として `ReceiptReader` は `RR`、`GetFileStatus` は `GF` となる。

### 2.2 処理識別子一覧

分割後の処理識別子はこの表で一元管理する。新しいテスト対象を追加するときは、採番前に重複を確認して表に追記する。

| 対象クラス | クラス識別子 | 対象メソッド | メソッド識別子 | 処理識別子 |
|---|---|---|---|---|
| ReceiptReader | RR | Read | RE | RR_RE |
| ReceiptWriter | RW | WriteTemplate | WT | RW_WT |
| ReceiptWriter | RW | WriteCorrections | WC | RW_WC |
| CsvWriter | CW | WriteRows | WR | CW_WR |
| ReceiptRepository | RR | GetMonthlyTotals | GM | RR_GM |
| ReceiptRepository | RR | GetReceiptsForExport | GR | RR_GR |
| InputFileOperations | IF | GetInputFiles | GI | IF_GI |
| InputFileOperations | IF | ComputeSha256 | CS | IF_CS |
| InputFileOperations | IF | MoveToProcessed | MT | IF_MT |
| SqlServerAccess | SS | OpenConnection | OC | SS_OC |
| SqlServerAccess | SS | OpenMasterConnection | OM | SS_OM |
| SqlServerAccess | SS | ReadSql | RS | SS_RS |
| BatchRunner | BR | Run | RU | BR_RU |
| Program | PR | Main | MA | PR_MA |

### 2.3 識別子が重複した場合

1. クラス識別子単独の重複は許容する。異なる処理に同じ `クラス識別子_メソッド識別子` を割り当てない。プロジェクト全体で確認し、例えば `RR_RE` と `RR_GM` は別の処理として扱う。
2. 重複した場合は、クラスの責務とメソッド名が適切か確認する。異なる責務が混在していればクラス分割を検討する。採番の都合だけで本体コードを変更しない。
3. 重複が残る場合は既存の識別子を維持し、新規対象の識別子を個別に協議する。決定した識別子と例外の理由を上の一覧に記録する。

### 2.4 テストメソッド名と表示名

以下の例は新しい採番規則を適用した表記である。読込テストは仕様書・コードともに処理識別子 RR_RE を使用する。

| 対象 | 規則 | 例 |
|---|---|---|
| ファイル、クラス、カテゴリー | ファイル名の拡張子を除いた名前をカテゴリーとし、クラス名には `Tests` を付ける | `Amount.vb`、`AmountTests`、`Amount` |
| 単一IDのメソッド | テストIDをそのまま使う | `Public Sub RR_RE_E03()` |
| 複数IDのメソッド | 同一処理・分類の連続するIDをまとめる。開始IDに続けて、終了IDの分類コードと連番をアンダースコアで結ぶ | `RR_RE_A02_A07` |
| 1つのIDに入力が1つ | `DataRow` の表示名をIDにする | `RR_RE_A04` |
| 1つのIDに入力が複数 | 仕様書の枝番と入力条件を組み合わせる | `RR_RE_A08-2_半角空白` |

準備・実行・検証の流れが同じで入力値や期待値だけが異なる場合は `DataRow` にまとめる。正常系と異常系で検証手順が異なる場合はメソッドを分ける。範囲に含まれないIDを挟まない。採番を変更するときは仕様書、データ、判定規則、メソッド名、表示名、関連文書の参照を同時に更新する。

## 3. 変数・引数・アクセス修飾子

| 対象 | 規則 | 例 |
|---|---|---|
| 定数・共通メソッド | PascalCase | `DefaultTotalAmount`、`AssertSingleRecord` |
| メンバー変数 | 先頭に `_` を付けたcamelCase | `_csvFilePath` |
| ローカル変数・引数 | camelCaseで用途を示す | `storeName`、`fieldName`、`byteIndex` |
| 期待値 | 入力値と区別するときは `expected` を付ける | `totalAmount`、`expectedTotalAmount` |
| 真偽値 | `is`、`has`、`can` などで条件を表す | `hasLastNewLine` |
| CSVデータ | 単一行と複数行を区別する | `row`、`rows`、`row1`、`row2` |
| 読込結果・例外 | 同じ用途では同じ名前を使う | `result`、`result1`、`result2`、`ex` |

- アクセス修飾子を明示する。テストは `Public Sub`、共通処理は利用範囲に応じて `Private`、`Private Protected`、`Protected` を使う。
- ローカル変数と引数は `As String` などで型を明示する。インスタンス生成時は `Dim lines As New List(Of String)` も使える。
- 共通インスタンスメソッドの呼び出しには `Me.` を付ける。メンバー変数と定数は名前で参照し、テスト対象やMSTestの共有メソッドは `ReceiptReader.Read`、`Assert.IsFalse` のようにクラス名で呼ぶ。

## 4. 正常系の書き方

「テストデータの準備」「実行」「検証」を空行で区切る。次の例は [RR_RE_D02](ReceiptReader.Read.Data.md#rr_re_d02) のうるう日を読み込むテストである。

```vb
<TestMethod>
Public Sub RR_RE_D02()
    ' テストデータの準備
    Dim row As String = Me.CreateCsvDataRow(purchaseDate:="2024-02-29")
    Me.CreateCsvFile(dataRow:=row)

    ' 実行
    Dim result As IReadOnlyList(Of ReceiptRecord) =
        ReceiptReader.Read(_csvFilePath, _paymentMethods, _categories)

    ' 検証
    Me.AssertSingleRecord(result, purchaseDate:=#2024-02-29#)
End Sub
```

| 期待件数 | 検証方法 |
|---|---|
| 0件 | `Me.AssertRecordCount(result, 0)` で戻り値が `Nothing` ではなく空の一覧であることを確認する |
| 1件 | `Me.AssertSingleRecord` に基準値と異なる期待値を名前付き引数で渡し、件数と全6項目を確認する |
| 複数件 | `Me.AssertRecordCount` で件数を確認し、入力順に全件を `Me.AssertRecord` で照合する |

例えば [RR_RE_R02](ReceiptReader.Read.Data.md#rr_re_r02) では、2件の順序が逆転した場合にも失敗するように検証する。

```vb
Me.AssertRecordCount(result, 2)
Me.AssertRecord(result(0), storeName:="店舗A")
Me.AssertRecord(result(1), storeName:="店舗B")
```

## 5. 異常系の書き方

例外を捕捉する処理は「実行・検証」にまとめる。次の例では空文字、半角空白、全角空白、タブをそれぞれ独立した入力として扱う。

```vb
<TestMethod>
<DataRow("", DisplayName:="RR_RE_A08-1_空欄")>
<DataRow(" ", DisplayName:="RR_RE_A08-2_半角空白")>
<DataRow("　", DisplayName:="RR_RE_A08-3_全角空白")>
<DataRow(vbTab, DisplayName:="RR_RE_A08-4_タブ")>
Public Sub RR_RE_A08(totalAmount As String)
    ' テストデータの準備
    Dim row As String = Me.CreateCsvDataRow(totalAmount:=totalAmount)
    Me.CreateCsvFile(dataRow:=row)

    ' 実行・検証
    Me.AssertValidationError("2 行目", "合計金額", "空欄")
End Sub
```

- `Me.AssertValidationError` は内部で `Read` を1回実行し、例外型が `ReceiptValidationException` と一致することを確認する。呼び出し前に同じ入力を読み込まない。
- 仕様書の検証項目を引数に渡す。データ行では行番号・項目名・理由、ヘッダーでは列番号や正しい列名などを指定する。句読点など、判定に不要な文言への依存を避ける。
- 最初のエラーだけを通知する [RR_RE_E03](ReceiptReader.Read.Data.md#rr_re_e03) では、返された例外を使って後続のエラーが含まれないことも確認する。

```vb
Dim ex As ReceiptValidationException =
    Me.AssertValidationError("2 行目", "購入日", "空欄")
Assert.IsFalse(ex.Message.Contains("合計金額"))
```

RR_RE_F08の `DecoderFallbackException` やRR_RE_F09の `FileNotFoundException` は、各ケースで `Assert.ThrowsExactly` を使って例外型を指定する。

## 6. テストデータと後片付け

- 基準値は定数に集約する。CSV入力値と変換後の期待値は型を区別し、例えば `DefaultTotalAmountText` は文字列、`DefaultTotalAmount` はLongとする。期待値は仕様から決める。
- 境界値や不正値は対象ケースに直接示す。例えば `"+1200"` の期待値は `1200L` とし、テスト内で入力を再解析して求めない。
- 通常の6列は `Me.CreateCsvDataRow` の名前付き引数で必要な列だけ変更する。完成した行への一括置換は別の列も変え得る。引用符は入力どおりに指定し、列数不正などの構造を試す場合は行全体を直接記述する。
- `Me.CreateCsvFile()` は基準行を1件出力する。`dataRow:=Nothing` も同じ動作になる。ヘッダーだけなら `hasDataRow:=False`、ヘッダーなしなら `header:=Nothing` を使う。不正なバイト列は `Me.CreateBinaryFile` で書き込む。
- `TestInitialize` で一時フォルダーと選択肢を毎回用意する。テスト間で状態を共有せず、実際の入力フォルダーやDBに依存しない。`TestCleanup` で専用フォルダーを削除し、予期しない削除失敗は記録して再送出する。
- RR_RE_E08・RR_RE_E09では、正常終了または例外捕捉の直後にファイルの存在を確認し、削除後に消えていることを検証する。共通の後片付けより先に行う。

## 7. コメントと空行

単独行のコメントは `'` の直後に半角空白を1文字置く。工程名以外のコメントには、特殊な入力や操作が必要な理由を書く。例えばRR_RE_S10では、改行を店舗名の一部として読み込ませるために引用符で囲むことを説明する。

| 場所 | 書式 |
|---|---|
| インデント | 半角空白4文字。継続行は1段下げる |
| 隣り合うメソッドの間 | 空行1行。説明コメントと属性は次のメソッドに付ける |
| 属性と宣言の間、宣言直後、終了行の直前 | 空行なし |
| 「実行」「検証」「実行・検証」の直前 | 空行1行 |
| 工程コメントと直後の処理の間 | 空行なし |
| 連続する空行 | 最大1行 |

## 8. 変更後の確認

リポジトリのルートで実行する。整形には PowerShell 7 と .NET SDK を使用する。

```powershell
# 整形が必要な場合に実行し、変更内容を確認する
pwsh -File ./scripts/Format-Tests.ps1

# ファイルを書き換えずに整形を検査する
pwsh -File ./scripts/Format-Tests.ps1 -Check

# 単体テストを全件実行する
dotnet test tests/Unit/UnitTests.vbproj -c Release
```

[整形スクリプト](../scripts/Format-Tests.ps1)は [EditorConfig](../tests/Unit/.editorconfig) と独自のコメント・空行ルールを適用する。[GitHub Actions](../.github/workflows/test-format.yml) の整形チェックは `-Check` を実行する。命名や検証内容はレビューで確認する。

- [ ] 処理識別子が一覧と一致し、テストIDが仕様書・データ・判定規則・コードで対応している。
- [ ] 仕様書の各入力に対応するテストが検出され、表示名が重複していない。
- [ ] データの変更が対象列だけに反映され、空白・引用符・改行の違いを保っている。
- [ ] 正常系では件数・順序・全項目、異常系では例外型と指定したエラー理由を検証している。
- [ ] 整形チェックと全テストが成功し、無関係な差分がない。

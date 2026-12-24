# ReceiptReader.Read 単体テスト仕様書

2026-12-24 ｜ 対象 [ReceiptReader.vb](../src/Batch/Csv/ReceiptReader.vb) ｜ [テストデータ](ReceiptReader.Read.Data.md) ｜ [業務仕様](BATCH_EUC_WORK_PLAN.md) ｜ [デシジョンテーブル](ReceiptReader.Read.Decisions.md)

## この仕様書の使い方

CSVを読み込んだときに、どのレコードが返るか、不正な入力をどの段階で検出するか、読込後にファイルを削除できるかを確認する。DB登録、ログ、後続ファイル制御、CSV出力は対象外。

**101件のテストIDを140通りの入力で確認する。** 同じIDに複数の入力がある場合は「RR_RE_O06-1」のように枝番を付けた。実行結果にも同じ枝番を表示する。各パターンは専用フォルダーと選択肢を用意して独立して実施する。RR_RE_I06は現行動作の記録用で、業務仕様は未確定。

| テスト対象 | 入力パターン数 | 実装ファイル |
|---|---:|---|
| [DV　基準CSV](#dv) | 1 | [DefaultValues.vb](../tests/Unit/ReceiptReader/TestCases/DefaultValues.vb) |
| [F　ファイル](#f) | 9 | [File.vb](../tests/Unit/ReceiptReader/TestCases/File.vb) |
| [H　ヘッダー](#h) | 15 | [Header.vb](../tests/Unit/ReceiptReader/TestCases/Header.vb) |
| [R　データ行](#r) | 12 | [DataRow.vb](../tests/Unit/ReceiptReader/TestCases/DataRow.vb) |
| [I　レシートID](#i) | 16 | [ReceiptId.vb](../tests/Unit/ReceiptReader/TestCases/ReceiptId.vb) |
| [D　購入日](#d) | 20 | [PurchaseDate.vb](../tests/Unit/ReceiptReader/TestCases/PurchaseDate.vb) |
| [S　店舗名](#s) | 20 | [StoreName.vb](../tests/Unit/ReceiptReader/TestCases/StoreName.vb) |
| [A　合計金額](#a) | 21 | [Amount.vb](../tests/Unit/ReceiptReader/TestCases/Amount.vb) |
| [O　支払方法・費目](#o) | 18 | [Options.vb](../tests/Unit/ReceiptReader/TestCases/Options.vb) |
| [E　複合条件・後処理](#e) | 8 | [Errors.vb](../tests/Unit/ReceiptReader/TestCases/Errors.vb) |

### 1. 入力を用意する

各表の左端のIDを選ぶと、[テストデータ仕様書](ReceiptReader.Read.Data.md)の該当箇所に移動する。入力例と個別の手順に従い、専用フォルダーに `test.csv` を作成する。RR_RE_F09ではファイルを作らない。

基準行はIDが空文字、購入日が2024-12-01、店舗名が東京商店、合計金額が1200、支払方法が現金、費目が食費。GとG2は[共通テストデータ](ReceiptReader.Read.Data.md#共通テストデータ)に示す別々のGUIDを表す。`<SP>` は半角空白、`<全角>` は全角空白、`<TAB>` はタブ1文字。

### 2. 読み込む

支払方法には「現金」「Card」、費目には「食費」「Food」を登録する。RR_RE_O07とRR_RE_O08では指定した片方の一覧だけを空にする。対象ファイルのパスとこの2つの一覧を順に渡し、`ReceiptReader.Read(path, paymentMethods, categories)` を実行する。RR_RE_D15〜RR_RE_D17 では第4引数に基準日 2026-12-22 を渡す。RR_RE_E07以外は1回だけ呼び出す。

### 3. 結果を判定する

- **正常終了**　例外が発生せず、戻り値が存在することを確認する。戻り値の一覧 の件数、並び順、各レコードの6項目をリンク先の期待値と照合する。「空文字」は長さ0の文字列で、Nothingや空白とは区別する。
- **異常終了**　「検証例外」は `ReceiptValidationException` を指す。指定の例外型と一致し、途中まで読んだデータも戻り値として返されないことを確認する。メッセージの確認語句はすべて含まれることを確認し、全文一致は求めない。行番号はヘッダーを1行目と数える。
- **後片付け**　RR_RE_E08とRR_RE_E09の削除確認を終えてから、各ケースの専用フォルダーを削除する。異常終了時も同様に片付ける。

| 期待値の列 | 戻り値のプロパティ | 型と確認方法 |
|---|---|---|
| レシートID | ReceiptId | String。英字の大小、ハイフンも照合 |
| 購入日 | PurchaseDate | DateTime。表の日付の午前0時（00:00:00） |
| 店舗名 | StoreName | String。空白、カンマ、引用符も照合 |
| 合計金額 | TotalAmount | Long。符号を含む整数値で比較 |
| 支払方法 | PaymentMethod | String。空欄のときは空文字 |
| 費目 | Category | String。空欄のときは空文字 |

自動テストはリポジトリのルートで `dotnet test tests/Unit/UnitTests.vbproj -c Release` を実行する。表の規則番号は[デシジョンテーブル](ReceiptReader.Read.Decisions.md)に対応する。実装メソッドは各データの末尾に記載した。同じ検証を行うケースは連番にまとめる。メソッド名は単一IDなら `RR_RE_A08`、複数IDなら開始IDと終了IDを結んだ `RR_RE_A02_A07` とする。表示名は1入力ならIDのみ、複数入力なら `RR_RE_A08-1_空欄` のようにID・枝番・入力条件を記す。

## DV

**基準CSV**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_DV01](ReceiptReader.Read.Data.md#rr_re_dv01) | 新規レシートの全6項目を読み取る | 基準行を変更せずに1件読む | 正常 1件 | 全6項目の値と型が基準どおり | DT-006、DT-014、DT-019、DT-021、DT-024 |

## F

**ファイル**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_F02](ReceiptReader.Read.Data.md#rr_re_f02) | BOMを省いたUTF-8 | UTF-8（BOMなし）で保存する。 | 検証例外 | `UTF-8 BOM`。 | DT-002 |
| [RR_RE_F03](ReceiptReader.Read.Data.md#rr_re_f03) | Shift-JISの日本語 | Shift-JIS（コードページ932、BOMなし）で保存する。 | 検証例外 | `UTF-8 BOM`。 | DT-002 |
| [RR_RE_F04](ReceiptReader.Read.Data.md#rr_re_f04) | 別の文字コードのBOM | UTF-16LE（先頭は FF FE）で保存する。 | 検証例外 | `UTF-8 BOM`。 | DT-002 |
| [RR_RE_F05](ReceiptReader.Read.Data.md#rr_re_f05) | 0バイトのファイル | 0バイト。何も書き込まない。 | 検証例外 | `UTF-8 BOM`。 | DT-002 |
| [RR_RE_F06-1](ReceiptReader.Read.Data.md#rr_re_f06-1) | BOMの先頭1バイトだけ | 16進バイト列　`EF` | 検証例外 | `UTF-8 BOM`。 | DT-002 |
| [RR_RE_F06-2](ReceiptReader.Read.Data.md#rr_re_f06-2) | BOMの先頭2バイトだけ | 16進バイト列　`EF BB` | 検証例外 | `UTF-8 BOM`。 | DT-002 |
| [RR_RE_F07](ReceiptReader.Read.Data.md#rr_re_f07) | BOMだけでヘッダーがない | 16進バイト列　`EF BB BF` | 検証例外 | `CSVヘッダー`。 | DT-004 |
| [RR_RE_F08](ReceiptReader.Read.Data.md#rr_re_f08) | 正しいBOMの後に不正なUTF-8がある | 基準CSVのBOMを残し、2行目「東京商店」の先頭1バイトだけを FF に上書き | `DecoderFallbackException` | 不正なバイトを代替文字に変換しない | DT-003 |
| [RR_RE_F09](ReceiptReader.Read.Data.md#rr_re_f09) | 指定したファイルが存在しない | 専用フォルダーだけを作成し、未作成のCSVのパスでReadを呼ぶ | `FileNotFoundException` | 指定したパスのファイルが見つからない | DT-001 |

## H

**ヘッダー**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_H02](ReceiptReader.Read.Data.md#rr_re_h02) | ヘッダーを省き、データ行から始める | ヘッダー行を丸ごと省き、基準データ行を先頭行にする | 検証例外 | `1列目`、`レシートID`。 | DT-004 |
| [RR_RE_H03](ReceiptReader.Read.Data.md#rr_re_h03) | 費目列が不足した5列のヘッダー | ヘッダー末尾の「,費目」を削除して5列にする | 検証例外 | `CSVヘッダー`、`6列`。 | DT-004 |
| [RR_RE_H04](ReceiptReader.Read.Data.md#rr_re_h04) | 備考列を追加した7列のヘッダー | ヘッダー末尾に「,備考」を追加して7列にする | 検証例外 | `CSVヘッダー`、`6列`。 | DT-004 |
| [RR_RE_H05-1](ReceiptReader.Read.Data.md#rr_re_h05-1) | 1列目の「レシートID」を「レシートIE」と誤記 | 列名を `レシートIE` に変更 | 検証例外 | `1列目`、`レシートID`。 | DT-004 |
| [RR_RE_H05-2](ReceiptReader.Read.Data.md#rr_re_h05-2) | 2列目の「購入日」を「購入」と誤記 | 列名を `購入` に変更 | 検証例外 | `2列目`、`購入日`。 | DT-004 |
| [RR_RE_H05-3](ReceiptReader.Read.Data.md#rr_re_h05-3) | 3列目の「店舗名」を「店舗」と誤記 | 列名を `店舗` に変更 | 検証例外 | `3列目`、`店舗名`。 | DT-004 |
| [RR_RE_H05-4](ReceiptReader.Read.Data.md#rr_re_h05-4) | 4列目の「合計金額」を「合計」と誤記 | 列名を `合計` に変更 | 検証例外 | `4列目`、`合計金額`。 | DT-004 |
| [RR_RE_H05-5](ReceiptReader.Read.Data.md#rr_re_h05-5) | 5列目の「支払方法」を「支払」と誤記 | 列名を `支払` に変更 | 検証例外 | `5列目`、`支払方法`。 | DT-004 |
| [RR_RE_H05-6](ReceiptReader.Read.Data.md#rr_re_h05-6) | 6列目の「費目」を「費」と誤記 | 列名を `費` に変更 | 検証例外 | `6列目`、`費目`。 | DT-004 |
| [RR_RE_H06](ReceiptReader.Read.Data.md#rr_re_h06) | 購入日と店舗名の順序を入れ替える | ヘッダーの2列目を店舗名、3列目を購入日に入れ替える | 検証例外 | `2列目`、`購入日`。 | DT-004 |
| [RR_RE_H07-1](ReceiptReader.Read.Data.md#rr_re_h07-1) | 列名「店舗名」の先頭に半角空白 | 列名を `<SP>店舗名` に変更 | 検証例外 | `3列目`、`店舗名`。 | DT-004 |
| [RR_RE_H07-2](ReceiptReader.Read.Data.md#rr_re_h07-2) | 列名「店舗名」の末尾に半角空白 | 列名を `店舗名<SP>` に変更 | 検証例外 | `3列目`、`店舗名`。 | DT-004 |
| [RR_RE_H08](ReceiptReader.Read.Data.md#rr_re_h08) | 列名を個別に二重引用符で囲む | 6列の列名を個別に二重引用符で囲み、区切りのカンマは外に置く | 正常 1件 | 引用符を除いて照合し、基準行を1件取得 | DT-006 |
| [RR_RE_H09](ReceiptReader.Read.Data.md#rr_re_h09) | ヘッダーの先頭の引用符を閉じない | ヘッダーの先頭に二重引用符を1つ追加し、閉じずに基準行を続ける | 検証例外 | `CSVヘッダーの形式`。 | DT-004 |
| [RR_RE_H10](ReceiptReader.Read.Data.md#rr_re_h10) | ヘッダーだけのファイルを読む | BOMと規定ヘッダーだけを書き込み、データ行を省く | 正常 0件 | 正常終了。一覧が空（0件） | DT-005 |

## R

**データ行**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_R02](ReceiptReader.Read.Data.md#rr_re_r02) | 2件を入力順に取得する | 基準行を2行用意し、店舗名を順に「店舗A」「店舗B」に変更 | 正常 2件 | 2件。先頭が店舗A、次が店舗B。他の5項目は両方とも基準値 | DT-006 |
| [RR_RE_R03](ReceiptReader.Read.Data.md#rr_re_r03) | 空行を読み飛ばす | RR_RE_R02の2行の間に文字を含まない行を1行挿入 | 正常 2件 | 空行を読み飛ばし、店舗A、店舗Bの順に2件 | DT-007 |
| [RR_RE_R04](ReceiptReader.Read.Data.md#rr_re_r04) | 半角空白だけの行を読み飛ばす | RR_RE_R02の2行の間に半角空白1文字だけの行を挿入 | 正常 2件 | 空白行を読み飛ばし、店舗A、店舗Bの順に2件 | DT-007 |
| [RR_RE_R05](ReceiptReader.Read.Data.md#rr_re_r05) | 費目列を区切りごと削除する | 基準行末尾の「,食費」を削除して5列にする | 検証例外 | `2 行目`、`列数が6列ではありません`。 | DT-008 |
| [RR_RE_R06](ReceiptReader.Read.Data.md#rr_re_r06) | 末尾の余分なカンマで7列になる | 基準行末尾の食費の後にカンマを1つ追加して7列にする | 検証例外 | `2 行目`、`列数が6列ではありません`。 | DT-008 |
| [RR_RE_R07](ReceiptReader.Read.Data.md#rr_re_r07) | 6項目すべてが空欄の行を検証する | 2行目にカンマ5個だけ（`,,,,,`）を書き込む | 検証例外 | `2 行目`、`購入日`、`空欄`。 | DT-025 |
| [RR_RE_R08](ReceiptReader.Read.Data.md#rr_re_r08) | 引用符内のカンマを店舗名に残す | 店舗名をCSV表記 `"東京,本店"` に置換 | 正常 1件 | 1件。StoreNameは `東京,本店`。カンマ以降も同じ列に保持 | DT-019 |
| [RR_RE_R09](ReceiptReader.Read.Data.md#rr_re_r09) | 連続する二重引用符を1文字に戻す | 店舗名をCSV表記 `"東京""本店"` に置換 | 正常 1件 | 1件。StoreNameは `東京"本店`。内部の引用符は1文字 | DT-019 |
| [RR_RE_R10](ReceiptReader.Read.Data.md#rr_re_r10) | 店舗名の引用符を閉じない | 店舗名の先頭に二重引用符を1つ追加し、閉じずに行を終える | 検証例外 | `2 行目`、`CSV形式が正しくありません`。 | DT-008 |
| [RR_RE_R11](ReceiptReader.Read.Data.md#rr_re_r11) | 最終行の末尾に改行を付けない | ヘッダーの後はCRLFで区切り、食費の直後でファイルを終える | 正常 1件 | 終端の改行がなくても基準行を1件取得 | DT-006 |
| [RR_RE_R12-1](ReceiptReader.Read.Data.md#rr_re_r12-1) | CRLFで行を区切る | ヘッダーとデータ行の末尾を両方ともCRLFにする。 | 正常 1件 | 基準行を1件取得。末尾に空レコードを追加しない | DT-006 |
| [RR_RE_R12-2](ReceiptReader.Read.Data.md#rr_re_r12-2) | LFで行を区切る | ヘッダーとデータ行の末尾を両方ともLFにする。 | 正常 1件 | 基準行を1件取得。末尾に空レコードを追加しない | DT-006 |

## I

**レシートID**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_I01](ReceiptReader.Read.Data.md#rr_re_i01) | 空欄のIDは空文字として返す | 基準行の先頭のカンマを残し、IDを空欄にする | 正常 1件 | 1件。ReceiptIdは空文字 | DT-011 |
| [RR_RE_I02](ReceiptReader.Read.Data.md#rr_re_i02) | 指定したIDと全6項目の値・型を確認する | 基準行の先頭のカンマの前にG（TD-003）を挿入して読み込む | 正常 1件 | IDはG。他の5項目は基準値。全6項目の型も照合 | DT-006、DT-011 |
| [RR_RE_I03](ReceiptReader.Read.Data.md#rr_re_i03) | 大文字のIDを小文字に正規化する | Gの英字をすべて大文字にしてIDに設定 | 正常 1件 | 1件。ReceiptIdは小文字のGに正規化 | DT-011 |
| [RR_RE_I04](ReceiptReader.Read.Data.md#rr_re_i04) | ハイフンを除いた32桁のID | レシートIDにハイフンをすべて除いたGを設定 | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_I05](ReceiptReader.Read.Data.md#rr_re_i05) | GUIDに変換できない文字列 | レシートIDに`abc`を設定 | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_I06](ReceiptReader.Read.Data.md#rr_re_i06) | 半角空白だけのID（暫定） | IDに半角空白1文字だけを設定 | 正常 1件 | 現行動作は1件、ReceiptIdは空文字（暫定） | DT-011 |
| [RR_RE_I07](ReceiptReader.Read.Data.md#rr_re_i07) | 同じIDが2回現れる | 基準行を2行用意し、両方のIDにGを設定 | 検証例外 | `3 行目`、`レシートID`、`重複`。 | DT-010 |
| [RR_RE_I08](ReceiptReader.Read.Data.md#rr_re_i08) | 大文字と小文字だけが異なるID | 2行目のIDにG、3行目にGの英字を大文字にした値を設定 | 検証例外 | `3 行目`、`レシートID`、`重複`。 | DT-010 |
| [RR_RE_I09](ReceiptReader.Read.Data.md#rr_re_i09) | 重複判定より先に形式を検証する | 2行目のIDにG、3行目にGのハイフンをすべて除いた値を設定 | 検証例外 | `3 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_I10](ReceiptReader.Read.Data.md#rr_re_i10) | 空欄のIDは重複扱いしない | 基準行をIDが空欄のまま2行続ける | 正常 2件 | 重複エラーは発生せず2件。ReceiptIdはいずれも空文字 | DT-011 |
| [RR_RE_I11](ReceiptReader.Read.Data.md#rr_re_i11) | 異なるIDを入力順に保持する | 2行目のIDにG、3行目にG2（TD-004）を設定 | 正常 2件 | 2件。ReceiptIdは入力順にG、G2 | DT-011 |
| [RR_RE_I12](ReceiptReader.Read.Data.md#rr_re_i12) | 全桁ゼロのID | IDに `00000000-0000-0000-0000-000000000000` を設定 | 検証例外 | `2 行目`、`レシートID`、`全桁ゼロ`。 | DT-009 |
| [RR_RE_I13-1](ReceiptReader.Read.Data.md#rr_re_i13-1) | IDを波括弧で囲む | `{G}` | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_I13-2](ReceiptReader.Read.Data.md#rr_re_i13-2) | IDを丸括弧で囲む | `(G)` | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_I14-1](ReceiptReader.Read.Data.md#rr_re_i14-1) | IDの先頭に半角空白 | `<SP>G` | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_I14-2](ReceiptReader.Read.Data.md#rr_re_i14-2) | IDの末尾に半角空白 | `G<SP>` | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |

## D

**購入日**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_D02](ReceiptReader.Read.Data.md#rr_re_d02) | うるう年の2月29日 | `2024-02-29` | 正常 1件 | 指定日の午前0時（DateTime） | DT-014 |
| [RR_RE_D03](ReceiptReader.Read.Data.md#rr_re_d03) | 平年の2月29日 | `2025-02-29` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D04](ReceiptReader.Read.Data.md#rr_re_d04) | 存在しない4月31日 | `2024-04-31` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D05](ReceiptReader.Read.Data.md#rr_re_d05) | 13月 | `2024-13-01` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D06](ReceiptReader.Read.Data.md#rr_re_d06) | 0日 | `2024-01-00` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D07](ReceiptReader.Read.Data.md#rr_re_d07) | スラッシュ区切り | `2024/12/01` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D08](ReceiptReader.Read.Data.md#rr_re_d08) | 月日が1桁 | `2024-1-1` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D09](ReceiptReader.Read.Data.md#rr_re_d09) | 時刻付きの日付 | `2024-12-01 12:00:00` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D10-1](ReceiptReader.Read.Data.md#rr_re_d10-1) | 購入日が空文字 | 空欄 | 検証例外 | `2 行目`、`購入日`、`空欄`。 | DT-025 |
| [RR_RE_D10-2](ReceiptReader.Read.Data.md#rr_re_d10-2) | 購入日が半角空白1文字 | `<SP>` | 検証例外 | `2 行目`、`購入日`、`空欄`。 | DT-025 |
| [RR_RE_D10-3](ReceiptReader.Read.Data.md#rr_re_d10-3) | 購入日が全角空白1文字 | `<全角>` | 検証例外 | `2 行目`、`購入日`、`空欄`。 | DT-025 |
| [RR_RE_D10-4](ReceiptReader.Read.Data.md#rr_re_d10-4) | 購入日がタブ1文字 | `<TAB>` | 検証例外 | `2 行目`、`購入日`、`空欄`。 | DT-025 |
| [RR_RE_D11-1](ReceiptReader.Read.Data.md#rr_re_d11-1) | 購入日の先頭に半角空白 | `<SP>2024-12-01` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D11-2](ReceiptReader.Read.Data.md#rr_re_d11-2) | 購入日の末尾に半角空白 | `2024-12-01<SP>` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D12](ReceiptReader.Read.Data.md#rr_re_d12) | DateTimeの最小日付 | `0001-01-01` | 正常 1件 | 指定日の午前0時（DateTime） | DT-014 |
| [RR_RE_D13](ReceiptReader.Read.Data.md#rr_re_d13) | DateTimeの最大日付は未来日 | `9999-12-31` | 検証例外 | `2 行目`、`購入日`、`未来日`。 | DT-013 |
| [RR_RE_D14](ReceiptReader.Read.Data.md#rr_re_d14) | 存在しない西暦0年 | `0000-01-01` | 検証例外 | `2 行目`、`購入日`、`yyyy-MM-dd 形式`。 | DT-012 |
| [RR_RE_D15](ReceiptReader.Read.Data.md#rr_re_d15) | 実行日の翌日 | 購入日を処理日の翌日（yyyy-MM-dd）に変更 | 検証例外 | `2 行目`、`購入日`、`未来日`。 | DT-013 |
| [RR_RE_D16](ReceiptReader.Read.Data.md#rr_re_d16) | 実行日の前日 | 購入日を処理日の前日（yyyy-MM-dd）に変更 | 正常 1件 | 指定日の午前0時（DateTime） | DT-014 |
| [RR_RE_D17](ReceiptReader.Read.Data.md#rr_re_d17) | 実行日の当日 | 購入日を処理日当日（yyyy-MM-dd）に変更 | 正常 1件 | 指定日の午前0時（DateTime） | DT-014 |

## S

**店舗名**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_S02](ReceiptReader.Read.Data.md#rr_re_s02) | 英字・数字・記号を保持する | `ABC-123&Co.` | 正常 1件 | 店舗名の文字数と内容が入力に完全一致 | DT-019 |
| [RR_RE_S03-1](ReceiptReader.Read.Data.md#rr_re_s03-1) | 店舗名が空文字 | 空欄 | 検証例外 | `2 行目`、`店舗名`、`空欄`。 | DT-015 |
| [RR_RE_S03-2](ReceiptReader.Read.Data.md#rr_re_s03-2) | 店舗名が半角空白1文字 | `<SP>` | 検証例外 | `2 行目`、`店舗名`、`空欄`。 | DT-015 |
| [RR_RE_S03-3](ReceiptReader.Read.Data.md#rr_re_s03-3) | 店舗名が全角空白1文字 | `<全角>` | 検証例外 | `2 行目`、`店舗名`、`空欄`。 | DT-015 |
| [RR_RE_S03-4](ReceiptReader.Read.Data.md#rr_re_s03-4) | 店舗名がタブ1文字 | `<TAB>` | 検証例外 | `2 行目`、`店舗名`、`空欄`。 | DT-015 |
| [RR_RE_S04-1](ReceiptReader.Read.Data.md#rr_re_s04-1) | 店舗名の先頭に半角空白 | `<SP>東京` | 検証例外 | `2 行目`、`店舗名`、`空白`。 | DT-017 |
| [RR_RE_S04-2](ReceiptReader.Read.Data.md#rr_re_s04-2) | 店舗名の末尾に半角空白 | `東京<SP>` | 検証例外 | `2 行目`、`店舗名`、`空白`。 | DT-017 |
| [RR_RE_S04-3](ReceiptReader.Read.Data.md#rr_re_s04-3) | 店舗名の両端に半角空白 | `<SP>東京<SP>` | 検証例外 | `2 行目`、`店舗名`、`空白`。 | DT-017 |
| [RR_RE_S04-4](ReceiptReader.Read.Data.md#rr_re_s04-4) | 店舗名の先頭に全角空白 | `<全角>東京` | 検証例外 | `2 行目`、`店舗名`、`空白`。 | DT-017 |
| [RR_RE_S04-5](ReceiptReader.Read.Data.md#rr_re_s04-5) | 店舗名の末尾に全角空白 | `東京<全角>` | 検証例外 | `2 行目`、`店舗名`、`空白`。 | DT-017 |
| [RR_RE_S04-6](ReceiptReader.Read.Data.md#rr_re_s04-6) | 店舗名の両端に全角空白 | `<全角>東京<全角>` | 検証例外 | `2 行目`、`店舗名`、`空白`。 | DT-017 |
| [RR_RE_S05](ReceiptReader.Read.Data.md#rr_re_s05) | 店舗名が1文字（上限100文字） | `店` | 正常 1件 | 店舗名の文字数と内容が入力に完全一致 | DT-019 |
| [RR_RE_S06](ReceiptReader.Read.Data.md#rr_re_s06) | 店舗名が101文字（上限100文字） | 「店」を101文字 | 検証例外 | `2 行目`、`店舗名`、`100文字`。 | DT-016 |
| [RR_RE_S07](ReceiptReader.Read.Data.md#rr_re_s07) | 店舗名が99文字（上限100文字） | 「店」を99文字 | 正常 1件 | 店舗名の文字数と内容が入力に完全一致 | DT-019 |
| [RR_RE_S08](ReceiptReader.Read.Data.md#rr_re_s08) | 店舗名が100文字（上限100文字） | 「店」を100文字 | 正常 1件 | 店舗名の文字数と内容が入力に完全一致 | DT-019 |
| [RR_RE_S09-1](ReceiptReader.Read.Data.md#rr_re_s09-1) | 店舗名の途中の半角空白を残す | `東京<SP>本店` | 正常 1件 | 店舗名の文字数と内容が入力に完全一致 | DT-019 |
| [RR_RE_S09-2](ReceiptReader.Read.Data.md#rr_re_s09-2) | 店舗名の途中の全角空白を残す | `東京<全角>本店` | 正常 1件 | 店舗名の文字数と内容が入力に完全一致 | DT-019 |
| [RR_RE_S10-1](ReceiptReader.Read.Data.md#rr_re_s10-1) | 引用符内の店舗名にCRLFを含める | `"東京<CRLF>本店"` | 検証例外 | `2 行目`、`店舗名`、`改行`。 | DT-018 |
| [RR_RE_S10-2](ReceiptReader.Read.Data.md#rr_re_s10-2) | 引用符内の店舗名にCRを含める | `"東京<CR>本店"` | 検証例外 | `2 行目`、`店舗名`、`改行`。 | DT-018 |
| [RR_RE_S10-3](ReceiptReader.Read.Data.md#rr_re_s10-3) | 引用符内の店舗名にLFを含める | `"東京<LF>本店"` | 検証例外 | `2 行目`、`店舗名`、`改行`。 | DT-018 |

## A

**合計金額**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_A02](ReceiptReader.Read.Data.md#rr_re_a02) | 負の金額 | `-1200` | 正常 1件 | 1件。TotalAmountはLongの-1200 | DT-021 |
| [RR_RE_A03](ReceiptReader.Read.Data.md#rr_re_a03) | 金額ゼロ | `0` | 正常 1件 | 1件。TotalAmountはLongの0 | DT-021 |
| [RR_RE_A04](ReceiptReader.Read.Data.md#rr_re_a04) | 先頭のプラス記号 | `+1200` | 正常 1件 | 1件。TotalAmountはLongの1200 | DT-021 |
| [RR_RE_A05](ReceiptReader.Read.Data.md#rr_re_a05) | 先頭のゼロ | `001200` | 正常 1件 | 1件。TotalAmountはLongの1200 | DT-021 |
| [RR_RE_A06](ReceiptReader.Read.Data.md#rr_re_a06) | Longの最大値 | `9223372036854775807` | 正常 1件 | 1件。TotalAmountはLongの9223372036854775807 | DT-021 |
| [RR_RE_A07](ReceiptReader.Read.Data.md#rr_re_a07) | Longの最小値 | `-9223372036854775808` | 正常 1件 | 1件。TotalAmountはLongの-9223372036854775808 | DT-021 |
| [RR_RE_A08-1](ReceiptReader.Read.Data.md#rr_re_a08-1) | 合計金額が空文字 | 空欄 | 検証例外 | `2 行目`、`合計金額`、`空欄`。 | DT-026 |
| [RR_RE_A08-2](ReceiptReader.Read.Data.md#rr_re_a08-2) | 合計金額が半角空白1文字 | `<SP>` | 検証例外 | `2 行目`、`合計金額`、`空欄`。 | DT-026 |
| [RR_RE_A08-3](ReceiptReader.Read.Data.md#rr_re_a08-3) | 合計金額が全角空白1文字 | `<全角>` | 検証例外 | `2 行目`、`合計金額`、`空欄`。 | DT-026 |
| [RR_RE_A08-4](ReceiptReader.Read.Data.md#rr_re_a08-4) | 合計金額がタブ1文字 | `<TAB>` | 検証例外 | `2 行目`、`合計金額`、`空欄`。 | DT-026 |
| [RR_RE_A09](ReceiptReader.Read.Data.md#rr_re_a09) | 小数 | `1200.5` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A10](ReceiptReader.Read.Data.md#rr_re_a10) | 引用符内の桁区切り | `"1,200"` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A11](ReceiptReader.Read.Data.md#rr_re_a11) | 全角円記号付き | `￥1200` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A12](ReceiptReader.Read.Data.md#rr_re_a12) | 全角数字 | `１２００` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A13](ReceiptReader.Read.Data.md#rr_re_a13) | 英字のみ | `ABC` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A14](ReceiptReader.Read.Data.md#rr_re_a14) | 指数表記 | `1E3` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A15](ReceiptReader.Read.Data.md#rr_re_a15) | Longの最大値を1超える | `9223372036854775808` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A16](ReceiptReader.Read.Data.md#rr_re_a16) | Longの最小値を1下回る | `-9223372036854775809` | 検証例外 | `2 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_A17-1](ReceiptReader.Read.Data.md#rr_re_a17-1) | 合計金額の先頭に半角空白 | `<SP>1200` | 検証例外 | `2 行目`、`合計金額`、`空白`。 | DT-020 |
| [RR_RE_A17-2](ReceiptReader.Read.Data.md#rr_re_a17-2) | 合計金額の末尾に半角空白 | `1200<SP>` | 検証例外 | `2 行目`、`合計金額`、`空白`。 | DT-020 |
| [RR_RE_A17-3](ReceiptReader.Read.Data.md#rr_re_a17-3) | 合計金額の両端に半角空白 | `<SP>1200<SP>` | 検証例外 | `2 行目`、`合計金額`、`空白`。 | DT-020 |

## O

**支払方法・費目**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_O02-1](ReceiptReader.Read.Data.md#rr_re_o02-1) | 支払方法だけが空欄 | 支払方法・費目を 空欄・`食費` に設定 | 正常 1件 | 支払方法・費目は 空文字・食費 | DT-024 |
| [RR_RE_O02-2](ReceiptReader.Read.Data.md#rr_re_o02-2) | 費目だけが空欄 | 支払方法・費目を `現金`・空欄 に設定 | 正常 1件 | 支払方法・費目は 現金・空文字 | DT-024 |
| [RR_RE_O03-1](ReceiptReader.Read.Data.md#rr_re_o03-1) | 支払方法に未登録の値を指定 | 支払方法・費目を `Quoカード`・`食費` に設定 | 検証例外 | `2 行目`、`支払方法`、`選択肢`。 | DT-022 |
| [RR_RE_O03-2](ReceiptReader.Read.Data.md#rr_re_o03-2) | 費目に未登録の値を指定 | 支払方法・費目を `現金`・`アクセサリー` に設定 | 検証例外 | `2 行目`、`費目`、`選択肢`。 | DT-023 |
| [RR_RE_O04-1](ReceiptReader.Read.Data.md#rr_re_o04-1) | 支払方法の登録値「Card」を小文字で入力 | 支払方法・費目を `card`・`食費` に設定 | 検証例外 | `2 行目`、`支払方法`、`選択肢`。 | DT-022 |
| [RR_RE_O04-2](ReceiptReader.Read.Data.md#rr_re_o04-2) | 費目の登録値「Food」を小文字で入力 | 支払方法・費目を `現金`・`food` に設定 | 検証例外 | `2 行目`、`費目`、`選択肢`。 | DT-023 |
| [RR_RE_O05-1](ReceiptReader.Read.Data.md#rr_re_o05-1) | 支払方法が半角空白1文字 | 支払方法・費目を `<SP>`・`食費` に設定 | 検証例外 | `2 行目`、`支払方法`、`空白`。 | DT-022 |
| [RR_RE_O05-2](ReceiptReader.Read.Data.md#rr_re_o05-2) | 費目が半角空白1文字 | 支払方法・費目を `現金`・`<SP>` に設定 | 検証例外 | `2 行目`、`費目`、`空白`。 | DT-023 |
| [RR_RE_O06-1](ReceiptReader.Read.Data.md#rr_re_o06-1) | 支払方法の先頭に半角空白 | 支払方法・費目を `<SP>現金`・`食費` に設定 | 検証例外 | `2 行目`、`支払方法`、`空白`。 | DT-022 |
| [RR_RE_O06-2](ReceiptReader.Read.Data.md#rr_re_o06-2) | 支払方法の末尾に半角空白 | 支払方法・費目を `現金<SP>`・`食費` に設定 | 検証例外 | `2 行目`、`支払方法`、`空白`。 | DT-022 |
| [RR_RE_O06-3](ReceiptReader.Read.Data.md#rr_re_o06-3) | 費目の先頭に半角空白 | 支払方法・費目を `現金`・`<SP>食費` に設定 | 検証例外 | `2 行目`、`費目`、`空白`。 | DT-023 |
| [RR_RE_O06-4](ReceiptReader.Read.Data.md#rr_re_o06-4) | 費目の末尾に半角空白 | 支払方法・費目を `現金`・`食費<SP>` に設定 | 検証例外 | `2 行目`、`費目`、`空白`。 | DT-023 |
| [RR_RE_O07-1](ReceiptReader.Read.Data.md#rr_re_o07-1) | 支払方法の選択肢が0件で入力あり | 支払方法の一覧を空にし、支払方法・費目を `現金`・`食費` に設定 | 検証例外 | `2 行目`、`支払方法`、`選択肢`。 | DT-022 |
| [RR_RE_O07-2](ReceiptReader.Read.Data.md#rr_re_o07-2) | 費目の選択肢が0件で入力あり | 費目の一覧を空にし、支払方法・費目を `現金`・`食費` に設定 | 検証例外 | `2 行目`、`費目`、`選択肢`。 | DT-023 |
| [RR_RE_O08-1](ReceiptReader.Read.Data.md#rr_re_o08-1) | 支払方法の選択肢が0件で入力なし | 支払方法の一覧を空にし、支払方法・費目を 空欄・`食費` に設定 | 正常 1件 | 支払方法・費目は 空文字・食費 | DT-024 |
| [RR_RE_O08-2](ReceiptReader.Read.Data.md#rr_re_o08-2) | 費目の選択肢が0件で入力なし | 費目の一覧を空にし、支払方法・費目を `現金`・空欄 に設定 | 正常 1件 | 支払方法・費目は 現金・空文字 | DT-024 |
| [RR_RE_O09](ReceiptReader.Read.Data.md#rr_re_o09) | 支払方法と費目を両方とも空欄にする | 支払方法・費目を 空欄・空欄 に設定 | 正常 1件 | 支払方法・費目は 空文字・空文字 | DT-024 |
| [RR_RE_O10](ReceiptReader.Read.Data.md#rr_re_o10) | 支払方法と費目を入れ替え、支払方法のエラーを先に確認する | 支払方法・費目を `食費`・`現金` に設定 | 検証例外 | `2 行目`、`支払方法`、`選択肢`。 | DT-022 |

## E

**複合条件・後処理**

| ID・データ | テスト目的 | 入力条件・操作 | 期待結果 | 検証項目 | 判定規則 |
|---|---|---|---|---|---|
| [RR_RE_E02](ReceiptReader.Read.Data.md#rr_re_e02) | 正常行の後で購入日が空欄になる | 2行目に基準行、3行目に購入日だけ空欄の行を置く | 検証例外 | `3 行目`、`購入日`、`空欄`。 | DT-025 |
| [RR_RE_E03](ReceiptReader.Read.Data.md#rr_re_e03) | 2行に別の不備があっても最初のエラーだけを通知する | 2行目は購入日だけ、3行目は合計金額だけを空欄にする | 検証例外 | `2 行目`、`購入日`、`空欄`。メッセージに「合計金額」が含まれないことも確認する。 | DT-025 |
| [RR_RE_E04](ReceiptReader.Read.Data.md#rr_re_e04) | 同一行の購入日・店舗名の空欄よりIDの検証を優先する | 2行目のIDをabcに変更し、同じ行の購入日と店舗名を空欄にする | 検証例外 | `2 行目`、`レシートID`、`GUID形式`。 | DT-009 |
| [RR_RE_E05](ReceiptReader.Read.Data.md#rr_re_e05) | 正常な2件に続く金額エラーの行番号を確認する | 2・3行目に基準行を置き、4行目だけ合計金額をabcに変更 | 検証例外 | `4 行目`、`合計金額`、`円単位の整数`。 | DT-020 |
| [RR_RE_E06](ReceiptReader.Read.Data.md#rr_re_e06) | 未登録の費目について行番号と項目名を通知する | 支払方法は現金のまま、費目だけを未登録の「アクセサリー」に変更 | 検証例外 | `2 行目`、`費目`、`選択肢`。 | DT-023 |
| [RR_RE_E07](ReceiptReader.Read.Data.md#rr_re_e07) | 同じファイルを再読込してもIDが重複扱いされない | IDにGを設定したCSVを一度だけ作成し、同一パスでReadを連続2回呼ぶ | 各回1件 | 各回1件でReceiptIdはG。他の5項目も基準値。前回のIDを重複扱いしない | DT-011 |
| [RR_RE_E08](ReceiptReader.Read.Data.md#rr_re_e08) | 正常終了後にCSVを削除できる | 基準CSVの読込後、ファイルの存在を確認し、TestCleanup前に削除 | 正常 1件 | 基準行を1件取得。削除時に例外が発生せず、削除後のFile.ExistsはFalse | DT-006 |
| [RR_RE_E09](ReceiptReader.Read.Data.md#rr_re_e09) | 店舗名エラーの後にCSVを削除できる | 店舗名だけ空欄にして読み込む。検証例外を捕捉後、ファイルの存在を確認し、TestCleanup前に削除 | 検証例外 | `2 行目`、`店舗名`、`空欄`。 例外後に削除でき、ファイルが残らない | DT-015 |

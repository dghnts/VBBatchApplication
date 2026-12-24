# 入力検証のコーディング規約

制定日 2026-12-21

画面アプリ（`src/App`）とバッチ（`src/Batch`）で、CSVなどの外部入力を受け取る処理に適用する。許可する値と書式は各機能の仕様で決め、型に応じて検証方法を選ぶ。以下のレシート固有の条件は[業務仕様](BATCH_EUC_WORK_PLAN.md)に基づく。コード例は実装時の指針を示す。

## 1. 入力値を保持して検証する

- CSVの文字コード、ヘッダー、列数を確認してから各項目を検証する。空行と、区切り文字で構成されたデータ行を区別する。
- 空白が判定に影響する場合、`TextFieldParser.TrimWhiteSpace = False` を設定する。検証前に `Trim()`、全角・半角変換、桁区切りの除去を行わない。
- 日付・数値の固定書式には `CultureInfo.InvariantCulture` を指定し、実行端末の地域設定による判定の違いを防ぐ。
- 外部入力には成否を返す `TryParseExact` や書式指定付きの `TryParse` を使う。検証済みで有効性が保証された内部データの型変換には `Parse` を使用できる。

## 2. 項目ごとの検証順序

各項目について次の順で該当する判定を行う。レシートCSVでは列順に検証し、最初の違反で読み込みを中断する。

| 順序 | 判定 | 実装の要点 |
|---|---|---|
| 1 | 必須・任意 | 必須項目は `String.IsNullOrWhiteSpace` で空欄を検出する。任意項目は仕様で許可した空欄のみ後続の検証を省略する。 |
| 2 | 文字数 | 固定長や上限がある場合に検証する。レシートIDは36文字、店舗名は1～100文字。 |
| 3 | 書式・型 | 許可した書式と型の範囲を確認する。変換に失敗した値は使用しない。 |
| 4 | 業務ルール | 未来日、全桁ゼロのGUID、店舗名の前後空白・改行、未登録の選択肢などを判定する。 |
| 5 | 重複 | 仕様で定めた方法で正規化してから、対象範囲内で重複を判定する。 |

例えば `,,,,,` は6列のデータ行として扱う。レシートIDは空欄を許可するため、最初の違反は購入日の必須エラーになる。空白文字だけのレシートIDは仕様未確定であり、I06 は暫定扱いとする。

## 3. 型別の実装例

以下は `System.Globalization` をインポートし、必須・任意の判定を終えた後の例。各例では `lineNumber` に入力行番号が入っているものとする。

### レシートID

D形式（8-4-4-4-12桁）のみを許可する。`Guid.TryParseExact` は前後の空白を許容するため、元の文字列の長さも確認する。英字の大小は区別しない。

```vb
Dim parsedId As Guid
If receiptId.Length <> 36 OrElse Not Guid.TryParseExact(receiptId, "D", parsedId) Then
    Throw New ReceiptValidationException(
        $"{lineNumber} 行目の「レシートID」はハイフン付き36文字のGUIDで指定してください。")
End If
If parsedId = Guid.Empty Then
    Throw New ReceiptValidationException(
        $"{lineNumber} 行目の「レシートID」に全桁ゼロは指定できません。")
End If
receiptId = parsedId.ToString("D")
If Not seenIds.Add(receiptId) Then
    Throw New ReceiptValidationException(
        $"{lineNumber} 行目のレシートIDがCSV内で重複しています。")
End If
```

`seenIds` はファイルを読むたびに新しい `HashSet(Of String)` を用意する。新規登録用の空欄は集合に追加しない。

### 日付

固定書式と実在する日付を同時に検証する。購入日の未来日判定は変換成功後に処理日と比較し、当日は許可する。

```vb
Dim purchaseDate As DateTime
If Not DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                              DateTimeStyles.None, purchaseDate) Then
    Throw New ReceiptValidationException(
        $"{lineNumber} 行目の「購入日」を yyyy-MM-dd 形式で指定してください。")
End If
```

### 円単位の金額

`Long.TryParse` に `NumberStyles.AllowLeadingSign` を指定する。レシートの合計金額は `0`、`-1200`、`+1200`、`001200` を許可する。前後の空白、桁区切り、小数、通貨記号、Longの範囲外の値は拒否する。

```vb
Dim totalAmount As Long
If Not Long.TryParse(value, NumberStyles.AllowLeadingSign,
                     CultureInfo.InvariantCulture, totalAmount) Then
    Throw New ReceiptValidationException(
        $"{lineNumber} 行目の「合計金額」を円単位の整数で指定してください。")
End If
```

### 文字列・選択肢

ヘッダー名の完全一致には `StringComparison.Ordinal` を使う。支払方法と費目はそれぞれ `StringComparer.Ordinal` で構築した集合を使い、入力された列に対応する集合で照合する。空文字は許可し、空白だけの値は選択肢として照合する。

## 4. エラー処理とテスト

- 必須エラーと形式エラーを区別する。例として、購入日が空欄なら「購入日」が空欄であることを、書式違反なら必要な書式を伝える。行番号、対象項目、修正に必要な情報を示し、入力行全体はログに残さない。
- 各機能の例外の扱いに従う。レシートCSVの項目違反は `ReceiptValidationException`、不正なUTF-8の復号失敗は `DecoderFallbackException` とする。ファイル未存在などの入出力例外を項目違反に変換しない。
- 正常系は取得件数、順序、全項目を確認する。異常系は原則として入力条件を1か所だけ変え、例外型と、独自の検証メッセージの行番号・項目名または理由を確認する。複数違反の優先順位は別ケースで確認する。
- 書式の許可範囲を変えるときは、許可例・拒否例・境界値を見直す。レシートCSVでは[単体テスト仕様書](ReceiptReader.Read.Tests.md)と[デシジョンテーブル](ReceiptReader.Read.Decisions.md)の対応も更新する。

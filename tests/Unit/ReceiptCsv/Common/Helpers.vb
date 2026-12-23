Imports System.Globalization
Imports System.IO
Imports System.Text

Partial Public MustInherit Class ReceiptCsvTestBase

    ' テスト用のCSVファイルを作成する
    Protected Sub CreateCsvFile(
        Optional header As String = CsvHeader,
        Optional dataRow As String = Nothing,
        Optional encoding As Encoding = Nothing,
        Optional newLine As String = vbCrLf,
        Optional hasLastNewLine As Boolean = True,
        Optional hasDataRow As Boolean = True)
        ' 指定がなければBOM付きのUTF-8を使用する
        If encoding Is Nothing Then
            encoding = New UTF8Encoding(True)
        End If

        ' ヘッダーとデータ行はそれぞれ省略できる
        Dim lines As New List(Of String)

        If header IsNot Nothing Then
            lines.Add(header)
        End If

        If hasDataRow Then
            lines.Add(If(dataRow, Me.CreateCsvDataRow()))
        End If

        Dim csvContent As String = String.Join(newLine, lines)

        ' 最終行の改行を追加
        If hasLastNewLine AndAlso lines.Count > 0 Then
            csvContent &= newLine
        End If

        ' CSVファイルを出力
        File.WriteAllText(_csvFilePath, csvContent, encoding)
    End Sub

    ' 文字コード変換を行わずに指定のバイト列を書き込む
    Protected Sub CreateBinaryFile(bytes As Byte())
        File.WriteAllBytes(_csvFilePath, bytes)
    End Sub

    ' 読込結果と取得件数を検証する
    Private Protected Sub AssertRecordCount(
        result As ReceiptFile,
        expectedCount As Integer)
        Assert.IsNotNull(result)
        Assert.IsNotNull(result.Records)
        Assert.AreEqual(expectedCount, result.Records.Count)
    End Sub

    ' 1件だけ取得したことと全6項目を検証する
    Private Protected Sub AssertSingleRecord(
        result As ReceiptFile,
        Optional storeName As String = DefaultStoreName,
        Optional receiptId As String = "",
        Optional purchaseDate As Nullable(Of DateTime) = Nothing,
        Optional totalAmount As Long = DefaultTotalAmount,
        Optional paymentMethod As String = DefaultPaymentMethod,
        Optional category As String = DefaultCategory)
        Me.AssertRecordCount(result, 1)
        Me.AssertRecord(
            result.Records(0),
            storeName:=storeName,
            receiptId:=receiptId,
            purchaseDate:=purchaseDate,
            totalAmount:=totalAmount,
            paymentMethod:=paymentMethod,
            category:=category)
    End Sub

    ' 1レコードの全6項目を検証する
    Private Protected Sub AssertRecord(
        record As ReceiptRecord,
        Optional storeName As String = DefaultStoreName,
        Optional receiptId As String = "",
        Optional purchaseDate As Nullable(Of DateTime) = Nothing,
        Optional totalAmount As Long = DefaultTotalAmount,
        Optional paymentMethod As String = DefaultPaymentMethod,
        Optional category As String = DefaultCategory)
        Assert.IsNotNull(record)
        Assert.AreEqual(receiptId, record.ReceiptId)
        Dim expectedPurchaseDate As DateTime =
            If(purchaseDate.HasValue,
               purchaseDate.Value,
               DateTime.ParseExact(
                   DefaultPurchaseDateText,
                   "yyyy-MM-dd",
                   CultureInfo.InvariantCulture))
        Assert.AreEqual(expectedPurchaseDate, record.PurchaseDate)
        Assert.AreEqual(storeName, record.StoreName)
        Assert.AreEqual(totalAmount, record.TotalAmount)
        Assert.AreEqual(paymentMethod, record.PaymentMethod)
        Assert.AreEqual(category, record.Category)
    End Sub

    ' CSV読込時の例外型とメッセージを検証する
    Private Protected Function AssertValidationError(
        ParamArray expectedMessages As String()
    ) As ReceiptValidationException
        ' 例外型の検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        ' エラーメッセージの検証
        For Each expectedMessage As String In expectedMessages
            Assert.Contains(expectedMessage, ex.Message)
        Next

        Return ex
    End Function

    ' 不正なCSVも再現できるよう、引用符や改行を加工せずに6項目を連結する
    Protected Function CreateCsvDataRow(
        Optional receiptId As String = "",
        Optional purchaseDate As String = DefaultPurchaseDateText,
        Optional storeName As String = DefaultStoreName,
        Optional totalAmount As String = DefaultTotalAmountText,
        Optional paymentMethod As String = DefaultPaymentMethod,
        Optional category As String = DefaultCategory
    ) As String
        Return $"{receiptId},{purchaseDate},{storeName},{totalAmount},{paymentMethod},{category}"
    End Function
End Class

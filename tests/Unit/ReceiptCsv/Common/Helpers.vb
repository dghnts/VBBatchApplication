Imports System.Globalization
Imports System.IO
Imports System.Text

Partial Public MustInherit Class ReceiptCsvTestBase

    ' テスト用CSVファイルを作成
    Protected Sub CreateCsvFile(
        Optional header As String = CsvHeader,
        Optional dataRow As String = Nothing,
        Optional encoding As Encoding = Nothing,
        Optional newLine As String = vbCrLf,
        Optional hasLastNewLine As Boolean = True,
        Optional hasDataRow As Boolean = True)

        ' 文字コードの初期設定
        If encoding Is Nothing Then
            encoding = New UTF8Encoding(True)
        End If

        ' CSVの内容を作成
        Dim lines As New List(Of String)

        If header IsNot Nothing Then
            lines.Add(header)
        End If

        If hasDataRow Then
            lines.Add(If(dataRow, CreateCsvDataRow()))
        End If

        Dim csvContent As String = String.Join(newLine, lines)

        ' 最終行の改行を追加
        If hasLastNewLine AndAlso lines.Count > 0 Then
            csvContent &= newLine
        End If

        ' CSVファイルを出力
        File.WriteAllText(_csvFilePath, csvContent, encoding)

    End Sub

    ' テスト用バイナリファイルを作成
    Protected Sub CreateBinaryFile(data As Byte())

        ' 指定されたバイト配列をファイルに出力
        File.WriteAllBytes(_csvFilePath, data)

    End Sub

    ' 基準レコードの検証
    Private Protected Sub AssertDefaultRecord(
        result As ReceiptFile,
        Optional storeName As String = DefaultStoreName,
        Optional receiptId As String = "",
        Optional purchaseDate As Nullable(Of DateTime) = Nothing,
        Optional totalAmount As Long = 1200L,
        Optional paymentMethod As String = DefaultPaymentMethod,
        Optional category As String = DefaultCategory
        )

        Assert.IsNotNull(result)
        Assert.AreEqual(1, result.Records.Count)

        AssertRecord(result.Records(0), storeName, receiptId, purchaseDate, totalAmount, paymentMethod, category)

    End Sub

    Private Protected Sub AssertRecord(
        record As ReceiptRecord,
        Optional storeName As String = DefaultStoreName,
        Optional receiptId As String = "",
        Optional purchaseDate As Nullable(Of DateTime) = Nothing,
        Optional totalAmount As Long = 1200L,
        Optional paymentMethod As String = "現金",
        Optional category As String = "食費")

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

    ' CSV読込時の検証例外を確認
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

    ' CSVデータ行を生成する
    Protected Function CreateCsvDataRow(
    Optional receiptId As String = "",
    Optional purchaseDate As String = DefaultPurchaseDateText,
    Optional storeName As String = DefaultStoreName,
    Optional totalAmount As String = DefaultAmount,
    Optional paymentMethod As String = DefaultPaymentMethod,
    Optional category As String = DefaultCategory
    ) As String

        Return $"{receiptId},{purchaseDate},{storeName},{totalAmount},{paymentMethod},{category}"

    End Function

End Class
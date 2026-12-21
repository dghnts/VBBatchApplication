Imports System.Text
Imports System.IO
Imports System.Runtime.InteropServices

Partial Public Class ReceiptCsvTests

    ' テスト用CSVファイルを作成
    Private Sub CreateCsvFile(
        Optional header As String = CsvHeader,
        Optional dataRow As String = CsvDataRow,
        Optional encoding As Encoding = Nothing,
        Optional newLine As String = vbCrLf,
        Optional hasLastNewLine As Boolean = True)

        ' 文字コードの初期設定
        If encoding Is Nothing Then
            encoding = New UTF8Encoding(True)
        End If

        ' CSVの内容を作成
        Dim lines As New List(Of String)

        If header IsNot Nothing Then
            lines.Add(header)
        End If

        If dataRow IsNot Nothing Then
            lines.Add(dataRow)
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
    Private Sub CreateBinaryFile(data As Byte())

        ' 指定されたバイト配列をファイルに出力
        File.WriteAllBytes(_csvFilePath, data)

    End Sub

    ' 基準レコードの検証
    Private Sub AssertDefaultRecord(
                                   result As ReceiptFile,
                                   Optional storeName As String = "東京商店",
                                   Optional receiptId As String = "")

        Assert.IsNotNull(result)
        Assert.AreEqual(1, result.Records.Count)

        AssertRecord(result.Records(0), storeName, receiptId)

    End Sub

    Private Sub AssertRecord(
    record As ReceiptRecord,
    Optional storeName As String = "東京商店",
    Optional receiptId As String = "")

        Assert.IsNotNull(record)
        Assert.AreEqual(receiptId, record.ReceiptId)
        Assert.AreEqual(New DateTime(2024, 12, 1), record.PurchaseDate)
        Assert.AreEqual(storeName, record.StoreName)
        Assert.AreEqual(1200L, record.TotalAmount)
        Assert.AreEqual("現金", record.PaymentMethod)
        Assert.AreEqual("食費", record.Category)

    End Sub

End Class
Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic.FileIO

Namespace VBSampleApp.Batch

    Friend NotInheritable Class ReceiptRecord
        Public Property ReceiptId As String
        Public Property PurchaseDate As DateTime
        Public Property StoreName As String
        Public Property TotalAmount As Long
        Public Property PaymentMethod As String
        Public Property Category As String
    End Class

    Friend NotInheritable Class ReceiptFile
        Public ReadOnly Property Records As IReadOnlyList(Of ReceiptRecord)

        Public Sub New(records As IReadOnlyList(Of ReceiptRecord))
            Me.Records = records
        End Sub

    End Class

    Friend NotInheritable Class ReceiptValidationException
        Inherits Exception

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub

    End Class

    Friend NotInheritable Class ReceiptCsv

        Private Shared ReadOnly ExpectedHeaders As String() = {
            "レシートID", "購入日", "店舗名", "合計金額", "支払方法", "費目"
        }

        Private Sub New()
        End Sub

        Public Shared Function Read(path As String,
                                    paymentMethods As ISet(Of String),
                                    categories As ISet(Of String)) As ReceiptFile
            EnsureUtf8Bom(path)

            Dim records As New List(Of ReceiptRecord)()
            Dim seenIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using reader As New StreamReader(path, New UTF8Encoding(True, True), False)
                Using parser As New TextFieldParser(reader)
                    parser.SetDelimiters(",")
                    parser.HasFieldsEnclosedInQuotes = True
                    parser.TrimWhiteSpace = False

                    Dim headers As String()
                    Try
                        headers = parser.ReadFields()
                    Catch ex As MalformedLineException
                        Throw New ReceiptValidationException($"CSVヘッダーの形式が正しくありません: {ex.Message}")
                    End Try

                    If headers Is Nothing OrElse headers.Length <> ExpectedHeaders.Length Then
                        Throw New ReceiptValidationException("CSVヘッダーは指定された6列である必要があります。")
                    End If

                    For index = 0 To ExpectedHeaders.Length - 1
                        If Not String.Equals(headers(index), ExpectedHeaders(index), StringComparison.Ordinal) Then
                            Throw New ReceiptValidationException($"CSVの{index + 1}列目は「{ExpectedHeaders(index)}」にしてください。")
                        End If
                    Next

                    While Not parser.EndOfData
                        Dim lineNumber = parser.LineNumber
                        Dim fields As String()
                        Try
                            fields = parser.ReadFields()
                        Catch ex As MalformedLineException
                            Throw New ReceiptValidationException($"{ex.LineNumber} 行目のCSV形式が正しくありません。")
                        End Try

                        If fields Is Nothing Then Continue While
                        If fields.Length = 1 AndAlso String.IsNullOrWhiteSpace(fields(0)) Then Continue While
                        If fields.Length <> ExpectedHeaders.Length Then
                            Throw New ReceiptValidationException($"{lineNumber} 行目の列数が6列ではありません。")
                        End If

                        records.Add(ParseRecord(fields, lineNumber, paymentMethods, categories, seenIds))
                    End While
                End Using
            End Using

            Return New ReceiptFile(records)
        End Function

        Public Shared Sub WriteTemplate(path As String)
            WriteRows(path, New String()() {
                ExpectedHeaders
            })
        End Sub

        Public Shared Sub WriteRows(path As String, rows As IEnumerable(Of String()))
            Dim directory = System.IO.Path.GetDirectoryName(path)
            If Not String.IsNullOrEmpty(directory) Then System.IO.Directory.CreateDirectory(directory)

            Using writer As New StreamWriter(path, False, New UTF8Encoding(True))
                For Each row In rows
                    writer.WriteLine(String.Join(",", row.Select(Function(value) Escape(value))))
                Next
            End Using
        End Sub

        Private Shared Function ParseRecord(fields As String(),
                                            lineNumber As Long,
                                            paymentMethods As ISet(Of String),
                                            categories As ISet(Of String),
                                            seenIds As ISet(Of String)) As ReceiptRecord
            Dim receiptId = fields(0)
            If Not String.IsNullOrWhiteSpace(receiptId) Then
                Dim parsedId As Guid

                ' 文字数・形式チェック
                If receiptId.Length <> 36 OrElse
                    Not Guid.TryParseExact(receiptId, "D", parsedId) Then
                    Throw New ReceiptValidationException(
                        $"{lineNumber} 行目の「レシートID」はGUID形式で指定してください。")
                End If

                ' 全桁ゼロチェック
                If parsedId = Guid.Empty Then
                    Throw New ReceiptValidationException(
                        $"{lineNumber} 行目の「レシートID」に全桁ゼロは指定できません。")
                End If

                ' GUIDの正規化
                receiptId = parsedId.ToString("D")

                ' 重複チェック
                If Not seenIds.Add(receiptId) Then
                    Throw New ReceiptValidationException($"{lineNumber} 行目のレシートIDがCSV内で重複しています。")
                End If
            Else
                receiptId = String.Empty
            End If

            ' 購入日の必須チェック
            If String.IsNullOrWhiteSpace(fields(1)) Then
                Throw New ReceiptValidationException($"{lineNumber} 行目の「購入日」が空欄です。")
            End If

            ' 購入日の形式チェック
            Dim purchaseDate As DateTime
            If Not DateTime.TryParseExact(fields(1),
                                          "yyyy-MM-dd",
                                          CultureInfo.InvariantCulture,
                                          DateTimeStyles.None,
                                          purchaseDate) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「購入日」を yyyy-MM-dd 形式で指定してください。")
            End If

            ' 購入日の未来日チェック
            If purchaseDate > DateTime.Today Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「購入日」に未来日は指定できません。")
            End If

            If String.IsNullOrWhiteSpace(fields(2)) Then
                Throw New ReceiptValidationException($"{lineNumber} 行目の「店舗名」が空欄です。")
            End If

            ' 店舗名の前後空白チェック
            If fields(2) <> fields(2).Trim(" "c, "　"c) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「店舗名」の前後に空白を含めることはできません。")
            End If

            ' 店舗名の桁数チェック
            If fields(2).Length > 100 Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「店舗名」が100文字を超えています。")
            End If

            ' 店舗名の改行チェック
            If fields(2).Contains(vbCr) OrElse
               fields(2).Contains(vbLf) Then

                Throw New ReceiptValidationException(
                $"{lineNumber} 行目の「店舗名」に改行を含めることはできません。")
            End If

            ' 合計金額の必須チェック
            If String.IsNullOrWhiteSpace(fields(3)) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「合計金額」が空欄です。")
            End If

            ' 合計金額の前後空白チェック
            If fields(3) <> fields(3).Trim(" "c, "　"c) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「合計金額」の前後に空白を含めることはできません。")
            End If

            Dim totalAmount As Long
            If Not Long.TryParse(fields(3),
                                 NumberStyles.AllowLeadingSign,
                                 CultureInfo.InvariantCulture,
                                 totalAmount) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「合計金額」を円単位の整数で指定してください。")
            End If

            ' 支払方法の前後空白チェック
            If fields(4) <> fields(4).Trim(" "c, "　"c) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「支払方法」の前後に空白を含めることはできません。")
            End If

            If fields(4).Length > 0 AndAlso Not paymentMethods.Contains(fields(4)) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「支払方法」が選択肢にありません。")
            End If

            ' 費目の前後空白チェック
            If fields(5) <> fields(5).Trim(" "c, "　"c) Then
                Throw New ReceiptValidationException(
                    $"{lineNumber} 行目の「費目」の前後に空白を含めることはできません。")
            End If

            If fields(5).Length > 0 AndAlso Not categories.Contains(fields(5)) Then
                Throw New ReceiptValidationException($"{lineNumber} 行目の「費目」が選択肢にありません。")
            End If

            Return New ReceiptRecord With {
                .ReceiptId = receiptId,
                .PurchaseDate = purchaseDate,
                .StoreName = fields(2),
                .TotalAmount = totalAmount,
                .PaymentMethod = fields(4),
                .Category = fields(5)
            }
        End Function

        Private Shared Sub EnsureUtf8Bom(path As String)
            Using stream As New FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read)
                ' ファイルサイズが3バイト未満の場合はBOM付きではないと判断する
                If stream.Length < 3 Then
                    Throw New ReceiptValidationException("CSVはUTF-8 BOM付きで保存してください。")
                End If

                ' 先頭の3バイトがBOMかどうかを確認する
                Dim bom(2) As Byte
                ' 先頭の3バイトを読み込む
                If stream.Read(bom, 0, bom.Length) <> bom.Length OrElse
                   bom(0) <> &HEF OrElse bom(1) <> &HBB OrElse bom(2) <> &HBF Then
                    Throw New ReceiptValidationException("CSVはUTF-8 BOM付きで保存してください。")
                End If
            End Using
        End Sub

        Private Shared Function Escape(value As String) As String
            If value Is Nothing Then Return String.Empty
            ' 値にカンマ、ダブルクォート、改行が含まれていない場合はそのまま返す
            If value.IndexOfAny({","c, """"c, ChrW(13), ChrW(10)}) < 0 Then Return value
            Return """" & value.Replace("""", """""") & """"
        End Function

    End Class

End Namespace
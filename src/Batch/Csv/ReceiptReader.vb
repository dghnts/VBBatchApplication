Option Strict On

Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic.FileIO
Imports VBSampleApp.Batch.Services

Namespace Csv
    Friend Module ReceiptReader
        Public Function Read(path As String,
                             paymentMethods As ISet(Of String),
                             categories As ISet(Of String),
                             Optional today As Date? = Nothing) As IReadOnlyList(Of ReceiptRecord)
            EnsureUtf8Bom(path)
            Dim expectedHeaders As String() = ReceiptSchema.Headers()
            Dim validator As New ReceiptValidator(paymentMethods, categories, If(today, Date.Today))

            Dim records As New List(Of ReceiptRecord)()
            Dim seenIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using reader As New StreamReader(path, New UTF8Encoding(True, True), False)
                Using parser As New TextFieldParser(reader)
                    parser.SetDelimiters(",")
                    parser.HasFieldsEnclosedInQuotes = True
                    parser.TrimWhiteSpace = False

                    CheckHeader(parser, expectedHeaders)

                    While Not parser.EndOfData
                        Dim lineNumber As Long = parser.LineNumber
                        Dim fields As String()
                        Try
                            fields = parser.ReadFields()
                        Catch ex As MalformedLineException
                            Throw New ReceiptValidationException($"{ex.LineNumber} 行目のCSV形式が正しくありません。")
                        End Try

                        If fields Is Nothing Then Continue While
                        If fields.Length = 1 AndAlso String.IsNullOrWhiteSpace(fields(0)) Then Continue While
                        If fields.Length <> expectedHeaders.Length Then
                            Throw New ReceiptValidationException($"{lineNumber} 行目の列数が6列ではありません。")
                        End If

                        records.Add(ParseRecord(fields, lineNumber, validator, seenIds))
                    End While
                End Using
            End Using

            Return records
        End Function

        Private Sub CheckHeader(parser As TextFieldParser, expectedHeaders As String())
            Dim headers As String()
            Try
                headers = parser.ReadFields()
            Catch ex As MalformedLineException
                Throw New ReceiptValidationException($"CSVヘッダーの形式が正しくありません: {ex.Message}")
            End Try

            If headers Is Nothing OrElse headers.Length <> expectedHeaders.Length Then
                Throw New ReceiptValidationException("CSVヘッダーは指定された6列である必要があります。")
            End If

            For index = 0 To expectedHeaders.Length - 1
                If Not String.Equals(headers(index), expectedHeaders(index), StringComparison.Ordinal) Then
                    Throw New ReceiptValidationException($"CSVの{index + 1}列目は「{expectedHeaders(index)}」にしてください。")
                End If
            Next
        End Sub

        Private Function ParseRecord(fields As String(), lineNumber As Long,
                                     validator As ReceiptValidator, seenIds As ISet(Of String)) As ReceiptRecord
            Dim id As String = Nothing
            Dim reason As String = validator.NormalizeId(fields(0), id)
            If reason IsNot Nothing Then Throw New ReceiptValidationException($"{lineNumber} 行目の{reason}")
            If id.Length > 0 AndAlso Not seenIds.Add(id) Then
                Throw New ReceiptValidationException($"{lineNumber} 行目のレシートIDがCSV内で重複しています。")
            End If

            Dim record As ReceiptRecord = Nothing
            reason = validator.Validate(fields, id, record)
            If reason IsNot Nothing Then Throw New ReceiptValidationException($"{lineNumber} 行目の{reason}")
            Return record
        End Function

        Private Sub EnsureUtf8Bom(path As String)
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
    End Module
End Namespace

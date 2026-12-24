Option Strict On

Imports System.Globalization

Namespace Services
    Friend NotInheritable Class ReceiptValidator
        Private ReadOnly _paymentMethods As ISet(Of String)
        Private ReadOnly _categories As ISet(Of String)
        Private ReadOnly _today As Date

        Public Sub New(paymentMethods As ISet(Of String), categories As ISet(Of String), today As Date)
            _paymentMethods = paymentMethods
            _categories = categories
            _today = today.Date
        End Sub

        Public Function NormalizeId(value As String, ByRef id As String) As String
            id = String.Empty
            If String.IsNullOrWhiteSpace(value) Then Return Nothing

            Dim parsed As Guid
            If value.Length <> 36 OrElse Not Guid.TryParseExact(value, "D", parsed) Then
                Return "「レシートID」はGUID形式で指定してください。"
            End If
            If parsed = Guid.Empty Then Return "「レシートID」に全桁ゼロは指定できません。"
            id = parsed.ToString("D")
            Return Nothing
        End Function

        Public Function Validate(fields As String(), id As String, ByRef record As ReceiptRecord) As String
            Dim purchaseDate As Date
            Dim amount As Long
            Dim reason As String = Me.ValidateDate(fields(1), purchaseDate)
            If reason IsNot Nothing Then Return reason
            reason = ValidateStore(fields(2))
            If reason IsNot Nothing Then Return reason
            reason = ValidateAmount(fields(3), amount)
            If reason IsNot Nothing Then Return reason
            reason = ValidateOption(fields(4), _paymentMethods, "支払方法")
            If reason IsNot Nothing Then Return reason
            reason = ValidateOption(fields(5), _categories, "費目")
            If reason IsNot Nothing Then Return reason

            record = New ReceiptRecord With {
                .ReceiptId = id,
                .PurchaseDate = purchaseDate,
                .StoreName = fields(2),
                .TotalAmount = amount,
                .PaymentMethod = fields(4),
                .Category = fields(5)
            }
            Return Nothing
        End Function

        Private Function ValidateDate(value As String, ByRef result As Date) As String
            If String.IsNullOrWhiteSpace(value) Then Return "「購入日」が空欄です。"
            If Not Date.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, result) Then
                Return "「購入日」を yyyy-MM-dd 形式で指定してください。"
            End If
            If result > _today Then Return "「購入日」に未来日は指定できません。"
            Return Nothing
        End Function

        Private Shared Function ValidateStore(value As String) As String
            If String.IsNullOrWhiteSpace(value) Then Return "「店舗名」が空欄です。"
            If value <> value.Trim(" "c, "　"c) Then Return "「店舗名」の前後に空白を含めることはできません。"
            If value.Length > 100 Then Return "「店舗名」が100文字を超えています。"
            If value.Contains(vbCr) OrElse value.Contains(vbLf) Then Return "「店舗名」に改行を含めることはできません。"
            Return Nothing
        End Function

        Private Shared Function ValidateAmount(value As String, ByRef result As Long) As String
            If String.IsNullOrWhiteSpace(value) Then Return "「合計金額」が空欄です。"
            If value <> value.Trim(" "c, "　"c) Then Return "「合計金額」の前後に空白を含めることはできません。"
            If Not Long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, result) Then
                Return "「合計金額」を円単位の整数で指定してください。"
            End If
            Return Nothing
        End Function

        Private Shared Function ValidateOption(value As String, choices As ISet(Of String), label As String) As String
            If value <> value.Trim(" "c, "　"c) Then Return $"「{label}」の前後に空白を含めることはできません。"
            If value.Length > 0 AndAlso Not choices.Contains(value) Then Return $"「{label}」が選択肢にありません。"
            Return Nothing
        End Function
    End Class
End Namespace

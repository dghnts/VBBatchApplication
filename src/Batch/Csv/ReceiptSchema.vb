Option Strict On

Namespace Csv
    Friend Module ReceiptSchema
        Public Function Headers() As String()
            Return {"レシートID", "購入日", "店舗名", "合計金額", "支払方法", "費目"}
        End Function
    End Module
End Namespace

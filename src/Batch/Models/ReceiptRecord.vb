Option Strict On

Namespace Models
    Friend NotInheritable Class ReceiptRecord
        Public Property ReceiptId As String
        Public Property PurchaseDate As DateTime
        Public Property StoreName As String
        Public Property TotalAmount As Long
        Public Property PaymentMethod As String
        Public Property Category As String
    End Class
End Namespace

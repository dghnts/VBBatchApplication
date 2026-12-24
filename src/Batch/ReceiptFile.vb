Option Strict On

Friend NotInheritable Class ReceiptFile
    Public ReadOnly Property Records As IReadOnlyList(Of ReceiptRecord)

    Public Sub New(records As IReadOnlyList(Of ReceiptRecord))
        Me.Records = records
    End Sub

End Class

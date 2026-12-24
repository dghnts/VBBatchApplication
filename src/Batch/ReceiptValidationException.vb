Option Strict On

Friend NotInheritable Class ReceiptValidationException
    Inherits Exception

    Public Sub New(message As String)
        MyBase.New(message)
    End Sub

End Class

Option Strict On

Namespace Csv
    Friend NotInheritable Class ReceiptValidationException
        Inherits Exception

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class
End Namespace

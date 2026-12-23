Imports System.Text
Imports Microsoft.CodeAnalysis.VisualBasic

Module CommentFormatter
    Function Format(source As String, path As String) As String
        Dim tree = VisualBasicSyntaxTree.ParseText(source)
        Dim lines = tree.GetText().Lines
        Dim output As New StringBuilder(source)

        ' 後ろから処理し、未処理のコメントの開始位置を維持する。
        For Each token In tree.GetRoot().DescendantTrivia().Reverse()
            If token.RawKind <> SyntaxKind.CommentTrivia Then Continue For
            Dim comment = token.ToString()
            If Not comment.StartsWith("'") OrElse comment.StartsWith("''") Then Continue For
            Dim line = lines.GetLineFromPosition(token.SpanStart)
            If source.Substring(line.Start, token.SpanStart - line.Start).Trim().Length > 0 Then Continue For
            Dim body = comment.Substring(1).TrimStart(" "c, ChrW(9))
            If body.Length = 0 OrElse comment = "' " & body Then Continue For
            Console.WriteLine($"{path}({line.LineNumber + 1}): コメント記号の直後は半角空白1文字にしてください。")
            output.Remove(token.SpanStart, comment.Length).Insert(token.SpanStart, "' " & body)
        Next
        Return output.ToString()
    End Function
End Module

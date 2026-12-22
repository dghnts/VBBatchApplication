Imports System.IO
Imports System.Text
Imports Microsoft.CodeAnalysis.VisualBasic

Module Program
    Function Main(args As String()) As Integer
        If args.Length < 2 OrElse (args(0) <> "check" AndAlso args(0) <> "write") Then Return 2
        Dim check = args(0) = "check"
        Dim violations As Integer = 0
        For Each path In args.Skip(1)
            Dim bytes = File.ReadAllBytes(path)
            Dim bom = Encoding.UTF8.GetPreamble()
            Dim hasBom = bytes.Take(bom.Length).SequenceEqual(bom)
            Dim encodingUtf8 As New UTF8Encoding(hasBom, True)
            Dim offset = If(hasBom, bom.Length, 0)
            Dim source = encodingUtf8.GetString(bytes, offset, bytes.Length - offset)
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
                violations += 1
                Console.WriteLine($"{path}({line.LineNumber + 1}): コメント記号の直後は半角空白1文字にしてください。")
                output.Remove(token.SpanStart, comment.Length).Insert(token.SpanStart, "' " & body)
            Next
            If Not check AndAlso output.ToString() <> source Then
                File.WriteAllText(path, output.ToString(), encodingUtf8)
            End If
        Next
        Return If(check AndAlso violations > 0, 1, 0)
    End Function
End Module

Imports System.Text
Imports Microsoft.CodeAnalysis.VisualBasic
Imports Microsoft.CodeAnalysis.VisualBasic.Syntax

Module BlankLineFormatter
    Function Format(source As String, path As String) As String
        Dim tree = VisualBasicSyntaxTree.ParseText(source)
        Dim root = tree.GetRoot()
        Dim lines = tree.GetText().Lines
        Dim blank As New HashSet(Of Integer)
        Dim noGapAfter As New HashSet(Of Integer)
        Dim noGapBefore As New HashSet(Of Integer)
        Dim separateBefore As New HashSet(Of Integer)
        Dim methodEnds As New HashSet(Of Integer)

        ' 文字列やXMLリテラル内の改行は空行として扱わない。
        For Each trivia In root.DescendantTrivia()
            If trivia.RawKind <> SyntaxKind.EndOfLineTrivia AndAlso
               trivia.RawKind <> SyntaxKind.CommentTrivia Then Continue For
            Dim line = lines.GetLineFromPosition(trivia.SpanStart)
            Dim index = line.LineNumber
            Dim text = line.ToString().Trim()
            If text.Length = 0 Then
                blank.Add(index)
            ElseIf trivia.RawKind = SyntaxKind.CommentTrivia Then
                Select Case text
                    Case "' テストデータの準備"
                        noGapAfter.Add(index)
                    Case "' 実行", "' 検証", "' 実行・検証"
                        separateBefore.Add(index)
                        noGapAfter.Add(index)
                End Select
            End If
        Next

        ' 空行があると属性がメソッド宣言から切り離される場合もある。
        For Each attribute In root.DescendantNodes(descendIntoTrivia:=True).OfType(Of AttributeListSyntax)()
            noGapAfter.Add(lines.GetLineFromPosition(attribute.Span.End).LineNumber)
        Next

        For Each method In root.DescendantNodes().OfType(Of MethodBlockSyntax)()
            Dim declaration = method.SubOrFunctionStatement
            Dim ending = method.EndSubOrFunctionStatement
            If ending.IsMissing Then Continue For
            noGapAfter.Add(lines.GetLineFromPosition(declaration.Span.End).LineNumber)
            noGapBefore.Add(lines.GetLineFromPosition(ending.SpanStart).LineNumber)
            methodEnds.Add(lines.GetLineFromPosition(ending.Span.End).LineNumber)

            ' 次のメソッドに付いた説明コメントや属性も一緒に区切る。
            Dim first = lines.GetLineFromPosition(method.SpanStart).LineNumber
            While first > 0 AndAlso lines(first - 1).ToString().TrimStart().StartsWith("'")
                first -= 1
            End While
            If first > 0 AndAlso methodEnds.Contains(first - 1) Then separateBefore.Add(first)
        Next

        Dim output As New StringBuilder(source.Length)
        Dim previous = -1
        For i As Integer = 0 To lines.Count - 1
            If blank.Contains(i) Then Continue For
            Dim count = i - previous - 1
            Dim desired = Math.Min(count, 1)
            If previous >= 0 AndAlso separateBefore.Contains(i) Then desired = 1
            If noGapAfter.Contains(previous) OrElse noGapBefore.Contains(i) Then desired = 0
            If desired <> count Then
                Console.WriteLine($"{path}({i + 1}): 直前の空行を{desired}行にしてください。")
            End If
            If desired = 1 Then
                Dim reference = If(count > 0, lines(i - 1), lines(previous))
                output.Append(source, reference.End, reference.EndIncludingLineBreak - reference.End)
            End If
            output.Append(source, lines(i).Start, lines(i).EndIncludingLineBreak - lines(i).Start)
            previous = i
        Next
        Return output.ToString()
    End Function
End Module

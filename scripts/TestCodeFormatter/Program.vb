Imports System.IO
Imports System.Text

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
            Dim output = CommentFormatter.Format(source, path)
            output = BlankLineFormatter.Format(output, path)
            If output <> source Then
                violations += 1
                If Not check Then File.WriteAllText(path, output, encodingUtf8)
            End If
        Next
        Return If(check AndAlso violations > 0, 1, 0)
    End Function
End Module

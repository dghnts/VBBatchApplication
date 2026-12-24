using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.VisualBasic;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using System.Text.RegularExpressions;
using K = Microsoft.CodeAnalysis.VisualBasic.SyntaxKind;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var directory = args[0];
bool tests = args.Contains("test");
var classes = new Dictionary<string, (SyntaxNode Start, int Lines)>(StringComparer.OrdinalIgnoreCase);
var ids = new HashSet<string>();
foreach (var file in File.ReadLines(args[1]).Distinct(StringComparer.OrdinalIgnoreCase))
{
    var relative = Path.GetRelativePath(directory, file);
    if (Regex.IsMatch(relative, @"(^|[\\/])(obj|bin|My Project)[\\/]|\.(Designer|g|generated)\.vb$", RegexOptions.IgnoreCase))
        continue;

    var root = VisualBasicSyntaxTree.ParseText(File.ReadAllText(file), path: file).GetCompilationUnitRoot();
    foreach (var (option, setting) in new[] { ("Strict", args[2]), ("Explicit", args[3]) })
    {
        var statement = root.Options.LastOrDefault(o => o.NameKeyword.ValueText.Equals(option, StringComparison.OrdinalIgnoreCase));
        if (statement == null ? !setting.Equals("On", StringComparison.OrdinalIgnoreCase) : statement.ValueKeyword.IsKind(K.OffKeyword))
            Report(statement as SyntaxNode ?? root, "VB101", $"Option {option} On を有効にしてください");
    }

    foreach (var type in root.DescendantNodes().OfType<TypeBlockSyntax>())
    {
        var start = type.BlockStatement;
        var name = start.Identifier.ValueText;
        Access(start, start.Modifiers);
        Name(start, name, type is InterfaceBlockSyntax ? "I[A-Z]" : "[A-Z]");
        var ns = string.Join(".", type.Ancestors().OfType<NamespaceBlockSyntax>().Reverse()
            .Select(n => n.NamespaceStatement.Name.ToString()));
        if (!tests && ns != Path.GetDirectoryName(relative)?.Replace(Path.DirectorySeparatorChar, '.'))
            Report(start, "VB102", "フォルダーと名前空間を一致させてください");
        if (!start.Modifiers.Any(K.PartialKeyword) && !type.Ancestors().OfType<TypeBlockSyntax>().Any()
            && name != Path.GetFileNameWithoutExtension(file) + (tests ? "Tests" : ""))
            Report(start, "VB103", $"{name} を対応する名前のファイルに分けてください");

        var key = ns + "." + name;
        var previous = classes.GetValueOrDefault(key);
        classes[key] = (previous.Start ?? start, previous.Lines + Lines(type));
    }

    foreach (var node in root.DescendantNodes())
    {
        switch (node)
        {
            case MethodStatementSyntax m:
                Access(m, m.Modifiers);
                if (tests && Attributes(m).Any(a => IsAttribute(a, "TestMethod")))
                    CheckIds(m, relative);
                else if (m.HandlesClause == null && m.ImplementsClause == null && !m.Modifiers.Any(K.OverridesKeyword))
                    Name(m, m.Identifier.ValueText, "[A-Z]");
                if (m.IsKind(K.FunctionStatement) && m.AsClause == null)
                    Report(m, "VB104", "戻り値の型を明示してください");
                break;
            case SubNewStatementSyntax ctor when !ctor.Modifiers.Any(K.SharedKeyword):
                Access(ctor, ctor.Modifiers);
                break;
            case PropertyStatementSyntax p:
                Access(p, p.Modifiers);
                Name(p, p.Identifier.ValueText, "[A-Z]");
                if (p.AsClause == null) Report(p, "VB104", "プロパティの型を明示してください");
                break;
            case ParameterSyntax p:
                Name(p, p.Identifier.Identifier.ValueText, "[a-z]");
                if (p.AsClause == null && p.Parent?.Parent is MethodBaseSyntax and not LambdaHeaderSyntax)
                    Report(p, "VB104", "引数の型を明示してください");
                break;
            case FieldDeclarationSyntax field:
                Access(field, field.Modifiers);
                break;
            case VariableDeclaratorSyntax v:
                var prefix = "[a-z]";
                if (v.Parent is FieldDeclarationSyntax f)
                    prefix = f.Modifiers.Any(K.ConstKeyword) || f.Modifiers.Any(K.SharedKeyword)
                        || f.Modifiers.Any(K.PublicKeyword) ? "[A-Z]" : "_[a-z]";
                if (v.Parent is LocalDeclarationStatementSyntax local && local.Modifiers.Any(K.ConstKeyword))
                    prefix = "[A-Z]";
                foreach (var n in v.Names) Name(n, n.Identifier.ValueText, prefix);
                if (v.AsClause == null && v.Initializer?.Value is not AnonymousObjectCreationExpressionSyntax)
                    Report(v, "VB104", "変数の型を As で明示してください");
                break;
            case MethodBlockBaseSyntax method:
                Metrics(method, tests);
                break;
        }
    }
}

foreach (var (start, lines) in classes.Values)
    Limit(start, "VB202", "クラス行数", lines, tests ? 300 : 200);

static void Report(SyntaxNode node, string id, string message)
{
    var span = node.GetLocation().GetLineSpan();
    var pos = span.StartLinePosition;
    var severity = id.StartsWith("VB1") ? "error" : "warning";
    if (severity == "error") Environment.ExitCode = 1;
    Console.WriteLine($"{span.Path}({pos.Line+1},{pos.Character+1}): {severity} {id}: {message}");
}

static void Access(SyntaxNode node, SyntaxTokenList modifiers)
{
    if (!modifiers.Any(t => t.Kind() is K.PrivateKeyword or K.PublicKeyword or K.FriendKeyword or K.ProtectedKeyword)
        && node.Parent is not InterfaceBlockSyntax)
        Report(node, "VB105", "アクセス修飾子を明示してください");
}

static void Name(SyntaxNode node, string name, string prefix)
{
    if (!Regex.IsMatch(name, "^" + prefix + "[a-zA-Z0-9]*$"))
        Report(node, "VB106", $"{name} を規約に合わせてください（{prefix} で開始、以降は英数字）");
}

static int Lines(SyntaxNode node)
{
    var lines = new HashSet<int>();
    foreach (var token in node.DescendantTokens(n => n is not AttributeListSyntax))
    {
        if (token.Span.IsEmpty) continue;
        var span = token.GetLocation().GetLineSpan();
        for (int i = span.StartLinePosition.Line; i <= span.EndLinePosition.Line; i++) lines.Add(i);
    }
    return lines.Count;
}

static void Limit(SyntaxNode node, string id, string label, int value, int max)
{
    if (value > max) Report(node, id, $"{label} {value}（目安 {max} 以下）。分割や簡素化を検討してください");
}

static void Metrics(MethodBlockBaseSyntax method, bool tests)
{
    Limit(method, "VB201", "メソッド行数", Lines(method), 50);
    Limit(method, "VB203", "引数数", method.BlockStatement.ParameterList?.Parameters.Count ?? 0, tests ? 7 : 5);
    static bool Branch(SyntaxNode n) => n is MultiLineIfBlockSyntax or SingleLineIfStatementSyntax
        or SelectBlockSyntax or ForOrForEachBlockSyntax or WhileBlockSyntax or DoLoopBlockSyntax;
    int depth = 0, complexity = 1;
    foreach (var n in method.DescendantNodes())
    {
        if (Branch(n)) depth = Math.Max(depth, n.AncestorsAndSelf().Count(Branch));
        if ((Branch(n) && n is not SelectBlockSyntax) || n.Kind() is K.ElseIfBlock or K.CaseBlock
            or K.CatchBlock or K.AndAlsoExpression or K.OrElseExpression or K.TernaryConditionalExpression)
            complexity++;
    }
    Limit(method, "VB204", "ネスト", depth, 3);
    Limit(method, "VB205", "循環的複雑度", complexity, 10);
}

static IEnumerable<AttributeSyntax> Attributes(MethodStatementSyntax m) => m.AttributeLists.SelectMany(l => l.Attributes);
static bool IsAttribute(AttributeSyntax a, string name) =>
    Regex.IsMatch(a.Name.ToString(), @"(^|\.)" + name + "(Attribute)?$", RegexOptions.IgnoreCase);

void CheckIds(MethodStatementSyntax m, string relative)
{
    var prefix = relative.StartsWith("ReceiptCsv" + Path.DirectorySeparatorChar) ? "([A-Z]{2}_[A-Z]{2}_)?" : "([A-Z]{2}_[A-Z]{2}_)";
    var match = Regex.Match(m.Identifier.ValueText, "^" + prefix + @"([A-Z]+)(\d{2})(?:_\2(\d{2}))?$");
    if (!match.Success)
    {
        Report(m, "VB107", "テスト名を RR_RE_A01 または RR_RE_A01_A03 形式にしてください");
        return;
    }
    var g = match.Groups;
    int first = int.Parse(g[3].Value), last = g[4].Success ? int.Parse(g[4].Value) : first;
    if (first == 0 || (g[4].Success && last <= first))
        Report(m, "VB107", "01 以上の昇順のテストIDにしてください");
    var expected = new HashSet<string>();
    for (int i = first; i <= last; i++)
    {
        var id = g[1].Value + g[2].Value + i.ToString("00");
        expected.Add(id);
        if (!ids.Add(id)) Report(m, "VB107", $"重複したテストID {id} を確認してください");
    }
    var names = new HashSet<string>();
    var seen = new HashSet<string>();
    foreach (var row in Attributes(m).Where(a => IsAttribute(a, "DataRow")))
    {
        var display = row.ArgumentList?.Arguments.OfType<SimpleArgumentSyntax>().FirstOrDefault(a =>
            a.NameColonEquals?.Name.Identifier.ValueText.Equals("DisplayName", StringComparison.OrdinalIgnoreCase) == true);
        var name = display?.Expression.GetFirstToken().ValueText ?? "";
        var id = name.Split('-')[0];
        if (!expected.Contains(id) || !Regex.IsMatch(name, "^" + id + @"(?:-[1-9]\d*_.+)?$") || !names.Add(name))
            Report(row, "VB107", "DisplayName を対象範囲内の一意なテストIDまたは枝番付きIDにしてください");
        seen.Add(id);
    }
    if ((last > first || seen.Count > 0) && !expected.SetEquals(seen))
        Report(m, "VB107", "範囲内の全IDを DataRow に指定してください");
}

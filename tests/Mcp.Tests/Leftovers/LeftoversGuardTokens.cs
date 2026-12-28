using System.Text;
using System.Text.RegularExpressions;

namespace Mcp.Tests.Leftovers;

/// <summary>The guard's <c>token</c> class (rule §2): the <c>RepoToken</c> constant must be written once, in the token file.</summary>
internal static class GuardTokens
{
    internal const string TokenFile = "tests/Mcp.Tests/Leftovers/OwnedToken.cs";
    private static readonly string[] ConstantExtensions = [".cs", ".mjs", ".js", ".cjs", ".sh", ".ps1", ".py"];

    private static readonly Regex TokenConstant = Rx(@"\bRepoToken\b\s*(?::\s*\w+\s*)?=\s*[""']([^""'\n]*)[""']");

    private sealed record Declaration(string File, int Line, string Value);

    private static Regex Rx(string pattern, RegexOptions options = RegexOptions.None) => new(pattern, options | RegexOptions.CultureInvariant);

    /// <summary>The ONE constant (rule §2): over every <c>.cs</c>, <c>.mjs</c>, <c>.js</c>, <c>.cjs</c>, <c>.sh</c>, <c>.ps1</c> and
    /// <c>.py</c> file of the tree (the folders the scan never enters excepted), a non-comment line that declares <c>RepoToken</c> must
    /// occur exactly once — in the token file — and carry <paramref name="token"/>.</summary>
    internal static IReadOnlyList<Finding> ConstantFindings(string repoRoot, string token)
    {
        if (!Directory.Exists(repoRoot)) return [new Finding(TokenFile, 1, "token", $"{repoRoot} does not exist — the token file cannot be read")];
        var declarations = GuardFiles.Walk(repoRoot).Order(StringComparer.Ordinal).Select(path => (Path: path, Relative: GuardFiles.RelativeTo(repoRoot, path)))
            .Where(file => IsScannable(file.Path, file.Relative)).SelectMany(file => DeclarationsIn(file.Path, file.Relative)).ToList();
        var found = declarations.SelectMany(d => ConstantProblems(d, token)).ToList();
        var declared = declarations.Count(d => d.File == TokenFile);
        if (declared != 1) found.Add(new Finding(TokenFile, 1, "token", $"{TokenFile} must declare RepoToken exactly once; it declares it {declared} time(s)"));
        return found;
    }

    private static bool IsScannable(string path, string relative) =>
        ConstantExtensions.Contains(Path.GetExtension(path).ToLowerInvariant()) && !LeftoversGuard.ExcludedFiles.Contains(relative);

    /// <summary>Every declaration of <c>RepoToken</c> on a non-comment line of the file.</summary>
    private static IEnumerable<Declaration> DeclarationsIn(string path, string relative) =>
        GuardText.SplitLines(File.ReadAllText(path, Encoding.UTF8)).Select((line, index) => (Line: line, Number: index + 1)).Where(l => !GuardText.IsComment(l.Line))
            .SelectMany(l => TokenConstant.Matches(l.Line).Select(m => new Declaration(relative, l.Number, m.Groups[1].Value)));

    private static IEnumerable<Finding> ConstantProblems(Declaration d, string token) =>
        (d.File == TokenFile ? [] : new[] { new Finding(d.File, d.Line, "token", $"RepoToken is declared here, outside {TokenFile} — the token is written once (rule §2)") })
            .Concat(d.Value == token ? [] : new[] { new Finding(d.File, d.Line, "token", $"RepoToken is `{d.Value}`, not the registered `{token}`") });
}

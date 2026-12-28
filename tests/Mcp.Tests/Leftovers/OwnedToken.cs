namespace Mcp.Tests.Leftovers;

/// <summary>THIS repository's token and the name it stands for. The guard counts <c>RepoToken</c>: it must be written once,
/// here. The <c>§</c> numbers in this folder's comments are sections of the test-leftovers contract (a shared rule, since
/// retired; this folder and <c>research/module_tests.md</c> are its home now).</summary>
public static class OwnedToken
{
    public const string RepoToken = "mcp"; // rule §1 — the ONLY place the token is written

    public const string RepoRow = "the MCP server"; // checked against RepositoryIdentity, outside this folder
}

using ClaudeStudioShared;
using Xunit;

namespace ClaudeStudioTests;

public class AuthStatusTests
{
    // Shapes captured from `claude auth status` (CLI 2.1.327) with isolated
    // CLAUDE_CONFIG_DIRs; personal fields dropped.
    private const string Gateway = """{"loggedIn":true,"authMethod":"oauth_token","apiProvider":"firstParty","email":null,"orgName":null}""";
    private const string ApiKey = """{"loggedIn":true,"authMethod":"api_key","apiProvider":"firstParty"}""";
    private const string ClaudeAi = """{"loggedIn":true,"authMethod":"claude.ai","apiProvider":"firstParty","email":"a@b.c"}""";
    private const string SignedOut = """{"loggedIn":false,"authMethod":"none","apiProvider":"firstParty"}""";

    [Fact]
    public void Parse_gateway_token_is_logged_in()
    {
        var s = AuthStatus.Parse(Gateway);
        Assert.NotNull(s);
        Assert.True(s!.LoggedIn);
        Assert.Equal("oauth_token", s.AuthMethod);
        Assert.Equal("firstParty", s.ApiProvider);
    }

    [Fact]
    public void Parse_signed_out_is_not_logged_in()
    {
        Assert.False(AuthStatus.Parse(SignedOut)!.LoggedIn);
    }

    [Fact]
    public void Parse_tolerates_text_around_the_json()
    {
        var s = AuthStatus.Parse("warning: update available\n" + ApiKey + "\n");
        Assert.True(s!.LoggedIn);
        Assert.Equal("api_key", s.AuthMethod);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Logged in as someone")]
    [InlineData("""{"authMethod":"api_key"}""")]
    [InlineData("""{"loggedIn":"yes"}""")]
    [InlineData("{ not json }")]
    public void Parse_returns_null_for_unexpected_output(string? output)
    {
        Assert.Null(AuthStatus.Parse(output));
    }

    [Theory]
    [InlineData(Gateway, "Auth token")]
    [InlineData(ApiKey, "API key")]
    [InlineData(ClaudeAi, null)]
    [InlineData(SignedOut, null)]
    [InlineData("""{"loggedIn":true,"authMethod":"api_key","apiProvider":"bedrock"}""", "Amazon Bedrock")]
    [InlineData("""{"loggedIn":true,"authMethod":"none","apiProvider":"vertex"}""", "Google Vertex AI")]
    [InlineData("""{"loggedIn":true,"authMethod":"api_key_helper","apiProvider":"firstParty"}""", "Api key helper")]
    public void MethodLabel_names_non_account_logins(string json, string? expected)
    {
        Assert.Equal(expected, AuthStatus.Parse(json)!.MethodLabel());
    }
}

using System.Net;
using StellarisAssistant.Services.Tablet;

namespace StellarisAssistant.Services.Tests;

public class TabletAccessTests
{
  [Theory]
  [InlineData("127.0.0.1", true)]
  [InlineData("::1", true)]
  [InlineData("10.0.0.5", true)]
  [InlineData("172.16.0.1", true)]
  [InlineData("172.31.255.1", true)]
  [InlineData("172.32.0.1", false)]
  [InlineData("192.168.1.20", true)]
  [InlineData("169.254.3.4", true)]
  [InlineData("::ffff:192.168.1.20", true)]
  [InlineData("fe80::1", true)]
  [InlineData("fd12:3456::1", true)]
  [InlineData("8.8.8.8", false)]
  [InlineData("100.64.0.1", false)]
  [InlineData("2001:4860::8888", false)]
  public void Only_the_local_network_gets_in(string address, bool allowed) =>
    Assert.Equal(allowed, TabletAccess.IsLocalNetwork(IPAddress.Parse(address)));

  [Theory]
  [InlineData("/", true)]
  [InlineData("", true)]
  [InlineData("/pair", true)]
  [InlineData("/_blazor", true)]
  [InlineData("/_blazor/negotiate", true)]
  [InlineData("/_framework/blazor.web.abc123.js", true)]
  [InlineData("/_content/StellarisAssistant.UI/StellarisAssistant.UI.bundle.scp.css", true)]
  [InlineData("/css/app.css", true)]
  [InlineData("/settings", false)]
  [InlineData("/library", false)]
  [InlineData("/StellarisAssistant.App.styles.css", false)]
  [InlineData("/_content/Other/x.js", false)]
  public void Only_the_tablets_own_paths_are_served(string path, bool allowed) =>
    Assert.Equal(allowed, TabletAccess.IsTabletPath(path));

  [Fact]
  public void Tokens_are_random_url_safe_and_compared_exactly()
  {
    var token = TabletAccess.NewToken();
    Assert.Equal(32, token.Length);
    Assert.DoesNotContain(token, c => c is '+' or '/' or '=');
    Assert.NotEqual(token, TabletAccess.NewToken());

    Assert.True(TabletAccess.TokensMatch(token, token));
    Assert.False(TabletAccess.TokensMatch(token[..^1] + (token[^1] == 'A' ? 'B' : 'A'), token));
    Assert.False(TabletAccess.TokensMatch(null, token));
    Assert.False(TabletAccess.TokensMatch("", ""));
  }

  [Fact]
  public void The_pairing_link_carries_the_token()
  {
    Assert.Equal("http://192.168.1.20:5180/pair?code=abc-_1", TabletAccess.PairingUrl("192.168.1.20", 5180, "abc-_1"));
    Assert.Equal("http://[fe80::1]:5180/pair?code=x", TabletAccess.PairingUrl("fe80::1", 5180, "x"));
  }
}

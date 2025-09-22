using Microsoft.Identity.Web;
using Microsoft.Kiota.Abstractions.Authentication;

namespace UWContractManager.Components.Helpers;

public class GraphClientTokenProvider : IAccessTokenProvider
{
  private readonly IConfiguration _configuration;
  private readonly ITokenAcquisition _tokenAcquisition;

  public GraphClientTokenProvider(ITokenAcquisition tokenAcquisition, IConfiguration configuration)
  {
    _tokenAcquisition = tokenAcquisition;
    _configuration = configuration;
  }

  public async Task<string> GetAuthorizationTokenAsync(Uri uri,
    Dictionary<string, object> additionalAuthenticationContext = default,
    CancellationToken cancellationToken = default)
  {
    var graphApiScopes = _configuration["MsGraph:Scopes"]?.Split(' ');
    var token = await _tokenAcquisition.GetAccessTokenForUserAsync(graphApiScopes);
    return token;
  }

  public AllowedHostsValidator AllowedHostsValidator { get; }
}

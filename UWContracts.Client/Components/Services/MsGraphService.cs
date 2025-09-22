using UWContractManager.Components.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Microsoft.Graph.Models.ODataErrors;

namespace UWContractManager.Components.Services;

public class MsGraphService : IMsGraphService
{
  private readonly List<string> _adminRoles;
  private readonly GraphServiceClient _graphClient;

  public MsGraphService(GraphServiceClient graphClient, IConfiguration configuration)
  {
    _graphClient = graphClient ?? throw new ArgumentNullException();
    _adminRoles = configuration.GetSection("AdminRoles").Get<List<string>>() ?? [];
  }

  public async Task<bool> IsCurrentUserAdmin()
  {
    try
    {
      var userGroupsResponse = await _graphClient.Me.MemberOf.GraphGroup.GetAsync();
      if (userGroupsResponse.OdataCount.Equals(0))
        return false;

      var isAdmin = userGroupsResponse.Value.Any(group =>
        _adminRoles.Any(role => role.Equals(group.DisplayName, StringComparison.InvariantCultureIgnoreCase)));

      return isAdmin;
    }
    catch (ODataError error)
    {
      Console.WriteLine($"An Api error occurred: {error.Error.Message} - {error.Error.Code}");
      return false;
    }
  }
}

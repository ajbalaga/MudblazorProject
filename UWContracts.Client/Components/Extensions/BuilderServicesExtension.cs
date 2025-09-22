using Microsoft.Graph;
using Microsoft.Identity.Web;
using Microsoft.Kiota.Abstractions.Authentication;
using MudBlazor.Services;
using UWContractManager.Components.Helpers;
using UWContractManager.Components.Services;
using UWContractManager.Components.Services.Contracts;
using UWContractManager.Components.ViewModel;

namespace UWContractManager.Components.Extensions;

public static class BuilderServicesExtension
{
  public static IServiceCollection AddServices(this IServiceCollection services)
  {
    services.AddTransient<IUWContractManagerService, UWContractManagerService>();
    services.AddMudServices();

    return services;
  }

  public static IServiceCollection AddMicrosoftGraph(this IServiceCollection services,
    IConfiguration configuration)
  {
    services.AddScoped(sp =>
    {
      var tokenAcquisition = sp.GetRequiredService<ITokenAcquisition>();
      var authenticationProvider =
        new BaseBearerTokenAuthenticationProvider(new GraphClientTokenProvider(tokenAcquisition,
          configuration));
      var graphServiceClient = new GraphServiceClient(authenticationProvider);
      return graphServiceClient;
    });

    services.AddScoped<IMsGraphService, MsGraphService>();

    return services;
  }

  public static IServiceCollection AddViewModels(this IServiceCollection services)
  {
    services.AddScoped<AuthorizationViewModel>();
    return services;
  }
}

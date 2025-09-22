using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UWContractManager.Components.Services.Contracts;

namespace UWContractManager.Components.ViewModel;

internal sealed partial class AuthorizationViewModel : ObservableObject
{
  private readonly IMsGraphService _msGraphService;

  [ObservableProperty] private bool _isAdmin;

  public AuthorizationViewModel(IMsGraphService msGraphService)
  {
    _msGraphService = msGraphService;
  }

  [RelayCommand]
  private async Task ValidateIfAdmin()
  {
    try
    {
      IsAdmin = await _msGraphService.IsCurrentUserAdmin();
    }
    catch (OperationCanceledException)
    {
      /*
       * This is okay to catch and in this case to ignore. The Cancellation will throw an
       * OperationCanceledException. For information read the following link:
       *
       * https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception
       */
    }
  }
}

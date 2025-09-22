namespace UWContractManager.Components.Services.Contracts;

public interface IMsGraphService
{
  Task<bool> IsCurrentUserAdmin();
}

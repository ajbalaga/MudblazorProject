namespace UWContractManager.Components.Services;

public interface IBaseService
{
  string? BaseUri { get; }
  HttpClient Client { get; }
}

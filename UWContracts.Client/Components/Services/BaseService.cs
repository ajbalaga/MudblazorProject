namespace UWContractManager.Components.Services;

public abstract class BaseService : IBaseService
{
  protected BaseService(IConfiguration configuration)
  {
    BaseUri = configuration.GetValue<string>("ServerSettings:BaseUri");
    CBGFormsURI = configuration.GetValue<string>("ServerSettings:CBGFormsURI");
    Client = new HttpClient();
  }

  public virtual string? BaseUri { get; }
  public virtual string? CBGFormsURI { get; }
  public HttpClient Client { get; }
}

namespace UWContracts.Server.Services;

public abstract class BaseService : IBaseService
{
    protected BaseService(IConfiguration configuration)
    {
        SalesforceCRMServer = configuration.GetValue<string>("ServerSettings:SalesforceCRMServer");
        Client = new HttpClient();
    }
    public virtual string? SalesforceCRMServer { get; }
    public HttpClient Client { get; }
}


namespace UWContracts.Server.Helper;

public class APISettings
{
    public string SecretKey { get; set; }
    public string ValidAudience { get; set; }
    public string ValidIssuer { get; set; }
}
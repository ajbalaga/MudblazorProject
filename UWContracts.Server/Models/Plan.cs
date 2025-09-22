namespace UWContracts.Server.Models;

public class Plan
{
    public string type { get; set; }
    public string abbr { get; set; }
    public string name { get; set; }
    public string deductible { get; set; }
    public int renewal_id { get; set; }
}
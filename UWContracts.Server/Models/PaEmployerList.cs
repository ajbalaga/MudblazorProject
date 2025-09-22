namespace UWContracts.Server.Models;

public class PaEmployerList
{
    public string Guid { get; set; }
    public int EmployerNumber { get; set; }
    public string EmployerName { get; set; }
    public int Status { get; set; }
    public DateTime EffectiveDate { get; set; }
}

public class PaEmployerListExtended : PaEmployerList
{
    public DateTime EffectiveDate { get; set; }
}

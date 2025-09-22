namespace UWContracts.Server.Helper;

public class Enums
{
    public enum HealthEquityType
    {
        NO,
        EE,
        ER,
        NULL
    }
    public enum ReportType
    {
        PDF,
        XLS
    }
    public enum ReportVariation
    {
        Fee_Distribution,
        Billed_Rates,
        Cobra_Rates,
        Billed_and_Cobra_Rates
    }
}
namespace UWContracts.Server.Models;

public class RFPUpdate
{
    public int EmployerNumber { get; set; }
    public string? Load { get; set; }
    public string? RateCategoryAgeBandedBlue { get; set; }
    public string? RateCategoryCompositeBlue { get; set; }
    public string? RateCategoryAgeBandedKaiser { get; set; }
    public string? RateCategoryCompositeKaiser { get; set; }
    public bool AllowComposite { get; set; }
    public bool AllowAgeBanded { get; set; }
    public bool IsComposite { get; set; }

    public bool IsEditEnabled { get; set; } = false;

    public string? Trust { get; set; }
    public string? TrustStage { get; set; }
}
   
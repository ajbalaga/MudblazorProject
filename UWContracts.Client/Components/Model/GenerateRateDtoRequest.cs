namespace UWContracts.Client.Components.Model;

public class GenerateRateDtoRequest
{
    public int BasicLifeAmount { get; set; }
    public IEnumerable<string> MedicalPlanAbbreviations { get; set; }
    public string DentalPlanAbbreviation{ get; set; }
    public string VisionPlanAbbreviation { get; set; }
    public string EapPlanAbbreviation { get; set; }
    public string LoadCode { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public string TrustName { get; set; }
    public string? BlueRateCategory { get; set; }
    public string? KPRateCategory { get; set; }
    public string? GroupName { get; set; }
    public bool IsComposite { get; set; }
    public int? GroupNumber { get; set; }
    public string HsaPayType { get; set; }
    public string GenerateURI { get; set; }
    public string Guid { get; set; }
}
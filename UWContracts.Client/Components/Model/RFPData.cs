namespace UWContracts.Client.Components.Model;
public class RFP
        {
            public bool IsEditEnabled { get; set; } = false;
            public string EmployerNumber { get; set; }
            public string? Name { get; set; }
            public string? accoundId { get; set; }
            public string? BrokerContactId { get; set; }
            public string? TrustStage { get; set; }
            public DateTime? EffectiveDate { get; set; }
            public DateTime EffectiveDateRequired
            {
                get
                {
                    if (EffectiveDate == null)
                        throw new InvalidOperationException("EffectiveDate must be set.");
                    return EffectiveDate.Value;
                }
            }

            public string? RateCategoryAgeBandedBlue { get; set; }
            public string? RateCategoryCompositeBlue { get; set; }
            public string? RateCategoryAgeBandedKaiser { get; set; }
            public string? RateCategoryCompositeKaiser { get; set; }
            public string? Load { get; set; }
            public bool AllowComposite { get; set; } = false;
            public bool AllowAgeBanded { get; set; } = false;
            public bool IsComposite { get; set; }= false;
            public string? Trust { get; set; }
            public BrokerContact? BrokerContact { get; set; }
            public string? Id { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }
public class BrokerContact
        {
            public string? AccountId { get; set; }
            public string? AccountName { get; set; }
            public int? SequenceNumber { get; set; }
            public int ActionFlag { get; set; }
            public string? Account { get; set; }
            public string? Name { get; set; }
            public string? LastName { get; set; }
            public string? FirstName { get; set; }
            public string? Email { get; set; }
            public string? Id { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

public class SaveRFPUpdate
{
    public bool IsEditEnabled { get; set; } = false;
    public string? EmployerNumber { get; set; }
    public string? Load { get; set; }
    public string? Trust { get; set; }
    public string? TrustStage { get; set; }
    public string? RateCategoryAgeBandedBlue { get; set; }
    public string? RateCategoryCompositeBlue { get; set; }
    public string? RateCategoryAgeBandedKaiser { get; set; }
    public string? RateCategoryCompositeKaiser { get; set; }
    public bool? AllowComposite { get; set; }
    public bool? AllowAgeBanded { get; set; }
    public bool? IsComposite { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public DateTime EffectiveDateRequired
    {
        get
        {
            if (EffectiveDate == null)
                throw new InvalidOperationException("EffectiveDate must be set.");
            return EffectiveDate.Value;
        }
    }
}


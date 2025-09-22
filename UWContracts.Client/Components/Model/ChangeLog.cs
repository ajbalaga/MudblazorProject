namespace UWContracts.Client.Components.Model;

public class ChangeLog
{
  public string ID { get; set; }
  public DateTime ChangeDate { get; set; }
  public string ChangeForm { get; set; }
  public string ChangeField { get; set; }
  public string ChangeUser { get; set; }
  public string BeforeValue { get; set; }
  public string AfterValue { get; set; }
  public string EmployerNumber { get; set; }
  public string RelatedGuid { get; set; }
}

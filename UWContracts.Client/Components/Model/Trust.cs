namespace UWContracts.Client.Components.Model;

public class Trust
{
  public int Id { get; set; }
  public string Abbr { get; set; }
  public string Name { get; set; }
  public int RenewalId { get; set; }

  // GetHashCode and to string overridden for MudBlazor selects components
  public override int GetHashCode()
  {
    return Name.GetHashCode();
  }

  public override string ToString()
  {
    return Name;
  }
}

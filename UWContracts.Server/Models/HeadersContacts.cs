namespace UWContracts.Server.Models;

public class HeadersContacts
{
    public string HeaderId { get; set; }
    public string Value { get; set; }
    public long Flag { get; set; }
    public bool IsExclusive { get; set; }
    public string Data { get; set; }

    // [DataType(DataType.Date)]
    // [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/dd/yyyy}")]
    public string UpdateDate { get; set; }
    public string UpdateUser { get; set; }
}
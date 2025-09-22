namespace UWContracts.Server.Models;

public class Trust
{
    public int Id { get; set; }
    public string Abbr { get; set; }
    public string Name { get; set; }
    public int renewalId { get; set; }
    public string RenewalPdfPath { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace UWContracts.Server.Models;

public class RateLevel
{
    public int RateId { get; set; }
    
    
    public string RateAlpha { get; set; }
    
    
    public string Type { get; set; }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UWContracts.Client.Components.Model;

public class PaRateCategory 
{
    private string _guid;

    [Key]
    [MaxLength(40)]
    public string PaEmployerGuid{ get; set; }
    
    public int? EmployerNumber { get; set; }
    public string? EmployerName{ get; set; }

    [MaxLength(5)]
    public string? AgeBandedBlue { get; set; }
   
        
    [MaxLength(5)]
    public string? AgeBandedKaiser { get; set; }
  

    [MaxLength(5)]
    public string? CompositeBlue { get; set; }
    
    
    [MaxLength(5)]
    public string? CompositeKaiser { get; set; } 
        
    [MaxLength(5)]
    public string? Load { get; set; }

}
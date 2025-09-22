namespace UWContracts.Server.Models;

public class UpdateUWContractRecord
{
    public string  guid { get; set; }
    public string? load_code { get; set; }
    public decimal? load_percentage { get; set; }
    public int? area { get; set; }
    public string? med_plan_1_abbr { get; set; }
    public string? med_plan_2_abbr { get; set; }
    public string? med_plan_3_abbr { get; set; }
    public string? med_plan_4_abbr { get; set; }
    public string? den_plan_abbr { get; set; }
    public string? vis_plan_abbr { get; set; }
    public string? eap_plan_abbr { get; set; }
    public string? pap_plan_abbr { get; set; }
    public string? basic_life { get; set; }
    public bool addtl_life { get; set; } = false;
    public int? rate_type { get; set; }
    public int? kp_rate_type { get; set; }
    public bool no_renewal { get; set; } =  false;
    public int? rate_type_c { get; set; }
    public int? kp_rate_type_c { get; set; }
    public bool is_composite { get; set; } =  false;
    public bool show_composite { get; set; } =  false;
    public bool allowAgeBanded { get; set; }
    public bool allowComposite { get; set; }
}
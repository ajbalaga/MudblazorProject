using UWContractManager.Components.Helpers;
using UWContracts.Client.Components.Model;

namespace UWContractManager.Components.Services;

public interface IUWContractManagerService
{
    Task<UWContractRecord> GetUWContractRecord(string guid);
    Task<int> SaveUWContractRecord(UpdateUWContractRecord contractRecord);
    Task<List<Trust>> GetTrusts();
    Task<List<LoadCodes>> GetLoadCodes(string trustName, DateTime? effectiveDate);
    Task<List<RateCategory>> GetRateCategories(bool isComposite, bool isBiit,bool isBiaw, DateTime? effectiveDate);
    Task<List<Plan>> GetPlans(int? renewalID, string planType);
    Task<List<BasicLifeOptions>> GetBasicLifeOptions(string groupNumber);
    Task<List<AreaOptions>> GetAreaOptions(string groupNumber);
    Task AddChangeLog(ChangeLog changeLog);
    Task<List<ChangeLog>> GetAllChangeLogsAsync();
    Task<byte[]> GenerateRatesReport(GenerateRateDtoRequest generateRateDto, Enums.ReportType reportType, Enums.ReportVariation rateVariation, string guid);
    Task<List<PaEmployerList>> GetPaEmployers(PaEmployerFilter filter);
    Task<IEnumerable<RFP>> GetRFPData(int empNum);
    Task<string> SaveRFPData(SaveRFPUpdate rfpUpdate);
    Task<PaRateCategory> GetPaRateCategories(int employerNumber, DateTime effectiveDate);
}
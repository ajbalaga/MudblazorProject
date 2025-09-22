using Microsoft.AspNetCore.Mvc;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public interface IUWContractRecordRepository
{
    Task<UWContractRecord> GetUWContractRecordAsync(string guid);
    Task<int> SaveContractRecord(UpdateUWContractRecord uwContractRecord);
    Task<List<Trust>> GetTrusts();
    Task<Trust> GetTrust(int id);
    Task<List<Plan>> GetPlans(int renewalId, string type);
    Task<List<RateCategory>> GetRateCategories(bool isComposite, bool isBiit, bool IsBiaw, DateTime? effectiveDate);
    Task<List<RateAlphaCategory>> GetRateAlphaCategories(bool isComposite, bool isBiit, bool IsBiaw, DateTime? effectiveDate);
    Task<List<LoadCodes>> GetLoadCodes(string trustName, DateTime? effectiveDate);
    Task<List<BasicLifeOptions>> GetBasicLifeOptions(string groupNumber);
    Task<List<AreaOptions>> GetAreaOptions(string groupNumber);
    Task<bool> AddChangeLog(ChangeLog changeLog);
    Task<List<ChangeLog>> GetAllChangeLog();
    Task<List<PaEmployerList>> GetPaEmployers(PaEmployerFilter filter);
    Task<string> GetAccountId(int empNum);
    Task<List<RFPUpdateResponse>> UpdateRFPData(RFPUpdate rfpUpdate);
    Task<PaRateCategory> GetRateCategories(int employerNumber, DateTime effectiveDate);
}
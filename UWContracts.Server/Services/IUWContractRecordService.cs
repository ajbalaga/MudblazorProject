using Microsoft.AspNetCore.Mvc;
using UWContracts.Server.Models;

namespace UWContracts.Server.Services;

public interface IUWContractRecordService
{
    Task<UWContractRecord> GetUWContractRecordAsync(string guid);
    Task<List<Trust>> GetTrustsAsync();
    Task<int> SaveContractRecord(UpdateUWContractRecord uwContractRecord);
    Task<List<Plan>> GetPlans(int renewalId, string type);
    Task<List<RateCategory>> GetRateCategories(bool isComposite, bool isBiit, bool isBiaw, DateTime effectiveDate);

    Task<List<RateAlphaCategory>> GetRateAlphaCategories(bool isComposite, bool isBiit, bool isBiaw, DateTime effectiveDate);
    Task<List<LoadCodes>> GetLoadCodes(string trustName, DateTime effectiveDate);
    Task<List<BasicLifeOptions>> GetBasicLifeOptions(string guid);
    Task<List<AreaOptions>> GetAreaOptions(string groupNumber);
    Task<bool> AddChangeLog(ChangeLog changeLog);
    Task<List<ChangeLog>> GetAllChangeLog();
    Task<List<PaEmployerList>> GetPaEmployers(PaEmployerFilter filter);
    Task<string> GetAccountId(int empNum);
    Task<string> GetRFPData(string acctID);
    Task<string> UpdateRFP(RFPUpdate rfpUpdate);
    Task<PaRateCategory> GetRateCategories(int employerNumber, DateTime effectiveDate);

}
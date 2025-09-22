using UWContracts.Server.Data;
using UWContracts.Server.Models;

namespace UWContracts.Server.Services
{
    public class UWContractRecordService : BaseService, IUWContractRecordService
    {
        private readonly IUWContractRecordRepository _repo;
        public UWContractRecordService(IUWContractRecordRepository repo, IConfiguration configuration) : base(configuration)
        {
            _repo = repo;
        }
        public async Task<UWContractRecord> GetUWContractRecordAsync(string guid)
        {
            return await _repo.GetUWContractRecordAsync(guid);
        }
        void NormalizeRate(ref int? rate)
        {
            if (rate.HasValue && rate > 200)
            {
                rate -= 200;
            }
        }

        public async Task<int> SaveContractRecord(UpdateUWContractRecord uwContractRecord)
        {
            return await _repo.SaveContractRecord(uwContractRecord);
        }
        public async Task<List<Plan>> GetPlans(int renewalId, string type)
        {
            return await _repo.GetPlans(renewalId, type);
        }
        public async Task<List<RateCategory>> GetRateCategories(bool isComposite, bool isBiit, bool isBiaw, DateTime effectiveDate)
        {
            return await _repo.GetRateCategories(isComposite, isBiit, isBiaw, effectiveDate);
        }
        public async Task<List<RateAlphaCategory>> GetRateAlphaCategories(bool isComposite, bool isBiit, bool isBiaw, DateTime effectiveDate)
        {
            return await _repo.GetRateAlphaCategories(isComposite, isBiit, isBiaw, effectiveDate);
        }
        public async Task<List<LoadCodes>> GetLoadCodes(string trustName, DateTime effectiveDate)
        {
            return await _repo.GetLoadCodes(trustName,effectiveDate);
        }
        public async Task<List<BasicLifeOptions>> GetBasicLifeOptions(string groupNumber)
        {
            return await _repo.GetBasicLifeOptions(groupNumber);
        }
        public async Task<List<Trust>> GetTrustsAsync()
        {
            return await _repo.GetTrusts();
        }
        public async Task<List<AreaOptions>> GetAreaOptions(string groupNumber)
        {
            return await _repo.GetAreaOptions(groupNumber);
        }
        public async Task<bool> AddChangeLog(ChangeLog changeLog)
        {
            return await _repo.AddChangeLog(changeLog);
        }
        public async Task<List<ChangeLog>> GetAllChangeLog()
        {
            return await _repo.GetAllChangeLog();
        }
        public async Task<List<PaEmployerList>> GetPaEmployers(PaEmployerFilter filter)
        {
            return await _repo.GetPaEmployers(filter);
        }
        public async Task<string> GetAccountId(int empNum)
        {
            try
            {
                var accountId = await _repo.GetAccountId(empNum);
                if (String.IsNullOrWhiteSpace(accountId))
                {
                    var urlPath = $"{SalesforceCRMServer}/GetAccountId/{empNum}";
                    HttpClient httpClient2 = new HttpClient();
                    var response = await httpClient2.GetAsync(urlPath);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }

                return accountId;
            }
            catch (Exception e)
            {
                throw new Exception($"An unexpected error occurred: {e.Message}", e);
            }
        }
        public async Task<string> GetRFPData(string acctID)
        {
            try
            {
                var urlPath = $"{SalesforceCRMServer}/Accounts/{acctID}/Rfps";
                HttpClient httpClient2 = new HttpClient();
                var response = await httpClient2.GetAsync(urlPath);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                throw new Exception($"An unexpected error occurred: {e.Message}", e);
            }
        }
        public async Task<string> UpdateRFP(RFPUpdate rfpUpdate)
        {
            try
            {
                var res = await _repo.UpdateRFPData(rfpUpdate);
                return res.FirstOrDefault().Guid;
            }
            catch (Exception e)
            {
                throw new Exception($"An unexpected error occurred: {e.Message}", e);
            }
        }
        public async Task<PaRateCategory> GetRateCategories(int employerNumber, DateTime effectiveDate)
        {
            try
            {
                return await _repo.GetRateCategories(employerNumber,effectiveDate);
            }
            catch (Exception e)
            {
                throw new Exception($"An unexpected error occurred: {e.Message}", e);
            }
        }
        
    }
}
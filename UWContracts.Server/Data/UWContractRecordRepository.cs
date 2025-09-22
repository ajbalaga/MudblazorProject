using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public class UWContractRecordRepository : IUWContractRecordRepository
{
    private readonly IRetentionDataAccess _retdb;
    private readonly IJupiterDataAccess _jupdb;
    private readonly FormsContext _formsContext;
    private readonly MongoDbContext _mongoDbContext;

    public UWContractRecordRepository(IRetentionDataAccess retdb, IJupiterDataAccess jupdb, FormsContext formsContext,MongoDbContext mongoDbContext)
    {
        _retdb = retdb;
        _jupdb = jupdb;
        _formsContext = formsContext;
        _mongoDbContext = mongoDbContext;
    }

    public async Task<UWContractRecord> GetUWContractRecordAsync(string guid)
    {
        var records = await _retdb.LoadDataAsync<UWContractRecord, dynamic>("sp_GetUWContractRecord", new { guid = guid });
        var record = records.FirstOrDefault();
        return record;
    }

    public async Task<List<Trust>> GetTrusts()
    {
        return await _jupdb.LoadDataAsync<Trust, dynamic>("spTrusts_GetAll", new { });
    }

    public async Task<Trust> GetTrust(int id)
    {
        var data = await _jupdb.LoadDataAsync<Trust, dynamic>("spTrusts_GetWithId", new { Id = id });
        return data.First();
    }

    public async Task<List<Plan>> GetPlans(int renewalId, string type)
    {
        return await _jupdb.LoadDataAsync<Plan, dynamic>("spPlans_GetAll", new { RenewalId = renewalId, PlanType = type });
    }

    public async Task<int> SaveContractRecord(UpdateUWContractRecord uwContractRecord)
    {
        var parameters = new
        {
            guid = uwContractRecord.guid,
            RateType = uwContractRecord.rate_type,
            RateTypeC = uwContractRecord.rate_type_c,
            KpRateType = uwContractRecord.kp_rate_type,
            KpRateTypeC = uwContractRecord.kp_rate_type_c,
            IsComposite = uwContractRecord.is_composite,
            ShowComposite = uwContractRecord.show_composite,
            AllowAgeBanded = uwContractRecord.allowAgeBanded,
            AllowComposite = uwContractRecord.allowComposite,
            Area = uwContractRecord.area,
            Med1Abbr = uwContractRecord.med_plan_1_abbr,
            Med2Abbr = uwContractRecord.med_plan_2_abbr,
            Med3Abbr = uwContractRecord.med_plan_3_abbr,
            Med4Abbr = uwContractRecord.med_plan_4_abbr,
            DenAbbr = uwContractRecord.den_plan_abbr,
            VisAbbr = uwContractRecord.vis_plan_abbr,
            EapAbbr = uwContractRecord.eap_plan_abbr,
            BasicLife = uwContractRecord.basic_life,
            AdditionalLife = uwContractRecord.addtl_life,
            LoadCode = uwContractRecord.load_code
        };
        var result = await _retdb.ExecuteStoredProcedureAsync("sp_UpdateUWContractRecord", parameters);
        return result;
    }

    public Task<List<RateCategory>> GetRateCategories(bool isComposite, bool isBiit, bool IsBiaw, DateTime? effectiveDate)
    {
        return _retdb.LoadDataAsync<RateCategory, dynamic>
            ("sp_GetRateLevels", new {IsComposite = isComposite, IsBiit = isBiit, IsBiaw = IsBiaw, EffectiveDate = effectiveDate });
    }
    public Task<List<RateAlphaCategory>> GetRateAlphaCategories(bool isComposite, bool isBiit, bool IsBiaw, DateTime? effectiveDate)
    {
        return _retdb.LoadDataAsync<RateAlphaCategory, dynamic>
            ("sp_GetRateLevels", new {IsComposite = isComposite, IsBiit = isBiit, IsBiaw = IsBiaw, EffectiveDate = effectiveDate });
    }
    public Task<List<LoadCodes>> GetLoadCodes(string trustName, DateTime? effectiveDate)
    {
        return _retdb.LoadDataAsync<LoadCodes, dynamic>
            ("sp_GetLoadCodes", new {TrustName = trustName, EffectiveDate = effectiveDate});
    }

    public async Task<List<BasicLifeOptions>> GetBasicLifeOptions(string groupNumber)
    {
        return await _retdb.LoadDataAsync<BasicLifeOptions, dynamic>("sp_GetBasicLifeOptions", new { Guid = groupNumber });
    }

    public async Task<List<AreaOptions>> GetAreaOptions(string groupNumber)
    {
        return await _retdb.LoadDataAsync<AreaOptions, dynamic>("sp_GetAreaOptions", new { Guid = groupNumber });
    }

    public async Task<bool> AddChangeLog(ChangeLog changeLog)
    {
        try
        {
            var userDetails = await GetUserDetails(changeLog.ChangeUser);
            changeLog.ChangeUser = $"{userDetails.FirstOrDefault().UserFirst} {userDetails.FirstOrDefault().UserLast}";
            await _mongoDbContext.ChangeLog.InsertOneAsync(changeLog);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task<List<ChangeLog>> GetAllChangeLog()
    {
        try
        {
            return await _mongoDbContext.ChangeLog.Find(_ => true).ToListAsync();
        }
        catch (Exception ex)
        {
            // Log the exception (optional)
            return null;
        }
    }

    public async Task<List<PaEmployerList>> GetPaEmployers(PaEmployerFilter filter)
    {
        return await _retdb.LoadDataAsync<PaEmployerList, dynamic>("sp_GetPaGuids", new { Guid = filter.Guid, EmployerNumber = filter.EmployerNumber, EmployerName = filter.EmployerName, Status = filter.Status, Trust = filter.Trust, EffectiveDate = filter.EffectiveDate });
        
    }

    private async Task<List<UserDetails>> GetUserDetails(string email)
    {
        return await _retdb.LoadDataAsync<UserDetails, dynamic>("sp_GetUserDetails", new { @UserEmailAddress = email });
    }
    
    public async Task<string> GetAccountId(int empNum)
    {
        var acctData= await _retdb.LoadDataAsync<AccountID, dynamic>("sp_GetAccountId", new { EmployerNumber = empNum});
        return acctData.FirstOrDefault().AccountId;
    }
    public async Task<List<RFPUpdateResponse>> UpdateRFPData(RFPUpdate rfpUpdate)
    {
        //LoadDataAsync<DynamicParameters, >("sp_UpdateFromRfp", parameters);
        var response =  await _retdb.LoadDataAsync<RFPUpdateResponse, dynamic>("sp_UpdateFromRfp", new
        {
            EmployerNumber = rfpUpdate.EmployerNumber,
            Load = rfpUpdate.Load,
            AgeBandedBlue = rfpUpdate.RateCategoryAgeBandedBlue,
            AgeBandedKaiser = rfpUpdate.RateCategoryAgeBandedKaiser,
            CompositeBlue = rfpUpdate.RateCategoryCompositeBlue,
            CompositeKaiser = rfpUpdate.RateCategoryCompositeKaiser,
            AllowComposite = rfpUpdate.AllowComposite,
            AllowAgeBanded = rfpUpdate.AllowAgeBanded,
            IsComposite = rfpUpdate.IsComposite
        });
        return response;

    }
    public async Task<PaRateCategory> GetRateCategories(int employerNumber, DateTime effectiveDate)
    {
        var res = await _retdb.LoadDataAsync<PaRateCategory, dynamic>("sp_GetPaRateCategoriesByEmployer", new { @EmployerNumber = employerNumber, @EffectiveDate = effectiveDate });
        var rateCategory = res?.FirstOrDefault();
        return rateCategory;
    }
}
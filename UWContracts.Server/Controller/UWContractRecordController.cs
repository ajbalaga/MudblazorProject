using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using UWContracts.Server.Models;
using UWContracts.Server.Services;

namespace UWContracts.Server.Controller;

[ApiController]
[Route("[controller]")]
public class APIController : ControllerBase
{
    private readonly IUWContractRecordService _service;

    public APIController(IUWContractRecordService service)
    {
        _service = service;
    }

    [HttpGet("[action]/{guid}")]
    public async Task<IActionResult> GetContractRecords(string guid)
    {
        var result = await _service.GetUWContractRecordAsync(guid);
        if (String.IsNullOrWhiteSpace(result.EmployerName)) throw new Exception("No UW contract were returned. Contact IT");
        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> Trusts()
    {
        var result = await _service.GetTrustsAsync();
        if (!result.Any()) throw new Exception("No Trusts were returned. Contact IT");
        return Ok(result);
    }

    [HttpPost("[action]")]
    public async Task<int> SaveContractRecord(UpdateUWContractRecord uwContractRecord)
    {
        var result = await _service.SaveContractRecord(uwContractRecord);
        return result;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetRateCategories(bool isComposite, bool isBiit, bool isBiaw, DateTime effectiveDate)
    {
        if (isBiaw && effectiveDate < new DateTime(2025, 10, 1) && isComposite)
        {
            var res = await _service.GetRateAlphaCategories(true, isBiit, true , effectiveDate);
            return Ok(res);
        }
        var result = await _service.GetRateCategories(isComposite, isBiit, isBiaw , effectiveDate);
        if (!result.Any()) throw new Exception("No rate categories were returned. Contact IT");
        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetLoadCodes(string trustName, DateTime effectiveDate)
    {
        var result = await _service.GetLoadCodes(trustName, effectiveDate);
        if (!result.Any()) throw new Exception("No load codes were returned. Contact IT");
        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetPlans(int renewalID, string type)
    {
        var result = await _service.GetPlans(renewalID, type);
        if (!result.Any()) throw new Exception("No plans codes were returned. Contact IT");
        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetBasicLifeOptions(string groupNumber)
    {
        var result = await _service.GetBasicLifeOptions(groupNumber);
        if (!result.Any()) throw new Exception("No basic life options were returned. Contact IT");
        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAreaOptions(string groupNumber)
    {
        var result = await _service.GetAreaOptions(groupNumber);
        if (!result.Any()) throw new Exception("No area options were returned. Contact IT");
        return Ok(result);
    }

    [HttpPost("[action]")]
    public async Task<bool> AddChangeLog(ChangeLog changeLog)
    {
        var result = await _service.AddChangeLog(changeLog);
        return result;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllChangeLog()
    {
        var result = await _service.GetAllChangeLog();
        if (!result.Any()) throw new Exception("No changelog/s returned. Contact IT");
        return Ok(result);
    }
    
    [HttpPost("[action]")]
    public async Task<IActionResult> GetPaEmployers(PaEmployerFilter filter)
    {
        if (filter.EffectiveDate.HasValue)
        {
            filter.EffectiveDate = filter.EffectiveDate.Value.Date;
        }
        var result = await _service.GetPaEmployers(filter);
        if (!result.Any()) throw new Exception("No PaEmployer/s returned. Contact IT");
        return Ok(result);
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetRFPData(int employerNumber)
    {
        var acctId = await _service.GetAccountId(employerNumber);
        var rfpData = await _service.GetRFPData(acctId);
        if (!rfpData.Any() || String.IsNullOrEmpty(rfpData)||rfpData=="[]") throw new Exception("No RFP Data returned. Contact IT");
        return Ok(rfpData);
        
    }
    
    [HttpPost("[action]")]
    public async Task<IActionResult> UpdateRFPData(RFPUpdate rfpUpdate)
    {
        return Ok(await _service.UpdateRFP(rfpUpdate));
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetPARateCategories(int employerNumber, DateTime effectiveDate)
    {
        var rateCategories = await _service.GetRateCategories(employerNumber, effectiveDate);

        if (rateCategories == null)
        {
            return NotFound(new
            {
                Message = "No rate category found. Please verify the employer number and effective date or contact IT."
            });
        }

        return Ok(rateCategories);

    }

}
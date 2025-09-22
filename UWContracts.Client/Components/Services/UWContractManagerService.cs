using System.Text;
using Microsoft.Graph;
using Newtonsoft.Json;
using System.Text.Json;
using UWContractManager.Components.Helpers;
using UWContracts.Client.Components.Model;
using UWContracts.Client.Components.Pages;

namespace UWContractManager.Components.Services
{
    public class UWContractManagerService : BaseService, IUWContractManagerService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UWContractManagerService(HttpClient httpClient, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(configuration)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public async Task<UWContractRecord> GetUWContractRecord(string guid)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetContractRecords/{guid}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsAsync<UWContractRecord>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<int> SaveUWContractRecord(UpdateUWContractRecord contractRecord)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUri}/API/SaveContractRecord", contractRecord);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsAsync<int>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<Trust>> GetTrusts()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/Trusts");
                return await response.Content.ReadAsAsync<List<Trust>>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<LoadCodes>> GetLoadCodes(string trustName, DateTime? effectiveDate)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetLoadCodes?trustName={trustName}&effectiveDate={effectiveDate:yyyy-MM-dd}");
                return await response.Content.ReadAsAsync<List<LoadCodes>>();
            }
            catch (HttpRequestException ex)
            {
                LogError(ex);
                throw new Exception($"Request error: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<RateCategory>> GetRateCategories(bool isComposite, bool isBiit,bool isBiaw, DateTime? effectiveDate)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetRateCategories?isComposite={isComposite}&isBiit={isBiit}&isBiaw={isBiaw}&effectiveDate={effectiveDate:yyyy-MM-dd}");
                return await response.Content.ReadAsAsync<List<RateCategory>>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<Plan>> GetPlans(int? renewalID, string planType)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetPlans?renewalID={renewalID}&type={planType}");
                return await response.Content.ReadAsAsync<List<Plan>>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<BasicLifeOptions>> GetBasicLifeOptions(string groupNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetBasicLifeOptions?groupNumber={groupNumber}");
                return await response.Content.ReadAsAsync<List<BasicLifeOptions>>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<AreaOptions>> GetAreaOptions(string groupNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetAreaOptions?groupNumber={groupNumber}");
                return await response.Content.ReadAsAsync<List<AreaOptions>>();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task AddChangeLog(ChangeLog changeLog)
        {
            try
            {
                changeLog.ChangeUser = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
                var response = await _httpClient.PostAsJsonAsync($"{BaseUri}/API/AddChangeLog", changeLog);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<List<ChangeLog>> GetAllChangeLogsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetAllChangeLog");
                response.EnsureSuccessStatusCode();
                var changeLogs = await response.Content.ReadAsAsync<List<ChangeLog>>();
                return changeLogs.OrderByDescending(cl => cl.ChangeDate).ToList();
            }
            catch (HttpRequestException httpEx)
            {
                LogError(httpEx);
                throw new Exception($"An HTTP error occurred: {httpEx.Message}", httpEx);
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        
        public async Task<byte[]> GenerateRatesReport(GenerateRateDtoRequest generateRateDto, Enums.ReportType reportType, Enums.ReportVariation rateVariation, string guid)
        {
            try
            {
                var generateUrl = "";
                if (reportType == Enums.ReportType.PDF)
                {
                    generateUrl = rateVariation switch
                    {
                        Enums.ReportVariation.Fee_Distribution =>
                            "/ParticipationAgreements/NewGroup-GenerateFeeDistributionPdf",
                        Enums.ReportVariation.Billed_Rates =>
                            "/ParticipationAgreements/NewGroup-GenerateBilledRatesPdf",
                        Enums.ReportVariation.Cobra_Rates => "/ParticipationAgreements/NewGroup-GenerateCobraRatesPdf",
                        Enums.ReportVariation.Billed_and_Cobra_Rates =>
                            "/ParticipationAgreements/NewGroup-GenerateCombinedRatesPdf",
                        _ => throw new ArgumentOutOfRangeException(nameof(rateVariation), rateVariation, null)
                    };
                }
                if (reportType == Enums.ReportType.XLS)
                {
                    generateUrl = rateVariation switch
                    {
                        Enums.ReportVariation.Billed_Rates =>
                            "/ParticipationAgreements/NewGroup-GenerateBilledRatesXls",
                        _ => throw new ArgumentOutOfRangeException(nameof(rateVariation), rateVariation, null)
                    };
                }

                generateRateDto.GenerateURI = generateUrl;

                var json = JsonConvert.SerializeObject(generateRateDto);

                var request = new HttpRequestMessage(HttpMethod.Post, $"{CBGFormsURI}{generateRateDto.GenerateURI}")
                {
                    Content = JsonContent.Create(generateRateDto)
                };
                //request.Headers.Add("X-Forwarded-For", "127.0.0.1"); //comment this in deployment

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }

        }

        public async Task<List<PaEmployerList>> GetPaEmployers(PaEmployerFilter filter)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUri}/API/GetPaEmployers", filter);
                response.EnsureSuccessStatusCode();
                var responseData = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<PaEmployerList>>(responseData);
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        private void LogError(Exception ex)
        {
            Console.WriteLine(ex.InnerException ?? ex);
        }
        
        public async Task<IEnumerable<RFP>> GetRFPData(int empNum)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUri}/API/GetRFPData?employerNumber={empNum}");
                response.EnsureSuccessStatusCode();
        
                var responseData = await response.Content.ReadAsStringAsync();

                var rfpData = JsonConvert.DeserializeObject<IEnumerable<RFP>>(responseData);

                if (rfpData == null)
                {
                    // Handle the case where the response is null
                    throw new Exception("The response returned null.");
                }

                return rfpData;
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        public async Task<string> SaveRFPData(SaveRFPUpdate rfpUpdate)
        {
            try
            {
                var responseData = "";
                var response = await _httpClient.PostAsJsonAsync($"{BaseUri}/API/UpdateRFPData", rfpUpdate);
                response.EnsureSuccessStatusCode();
                responseData = await response.Content.ReadAsStringAsync();
                return responseData;
                
                
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }
        
        public async Task<PaRateCategory> GetPaRateCategories(int employerNumber, DateTime effectiveDate)
        {
            try
            {
                string formattedDate = effectiveDate.ToString("yyyy-MM-dd");
                var response = await _httpClient.GetAsync(
                    $"{BaseUri}/API/GetPARateCategories?employerNumber={employerNumber}&effectiveDate={formattedDate}"
                );

                var rateCategory = await response.Content.ReadAsAsync<PaRateCategory>();

                if (rateCategory == null || string.IsNullOrEmpty(rateCategory.PaEmployerGuid))
                {
                    return null;
                }

                return rateCategory;
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10291856EAPD7111FinalSub.Models.ApiDtos;
using ST10291856EAPD7111FinalSub.Services;

namespace ST10291856EAPD7111FinalSub.Controllers
{
    [Authorize]
    public class FinancialController : Controller
    {
        private readonly IApiClientService _apiClient;
        private readonly ILogger<FinancialController> _logger;

        public FinancialController(IApiClientService apiClient, ILogger<FinancialController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var summaryResponse = await _apiClient.GetAsync<ApiResponse<FinancialSummaryDto>>("api/financial/summary");
            var ratesResponse = await _apiClient.GetAsync<ApiResponse<Dictionary<string, decimal>>>("api/financial/rates?baseCurrency=USD");

            ViewBag.ExchangeRates = ratesResponse?.Data ?? new Dictionary<string, decimal>();
            ViewBag.TotalCost = summaryResponse?.Data?.TotalCost ?? 0;
            ViewBag.PendingCost = summaryResponse?.Data?.TotalPendingCost ?? 0;
            return View();
        }

        public IActionResult ConvertCurrency() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConvertCurrency(decimal amount, string fromCurrency, string toCurrency)
        {
            if (amount <= 0)
            {
                ViewBag.Error = "Please enter a valid amount";
                return View();
            }
            var request = new CurrencyConversionRequestDto { Amount = amount, FromCurrency = fromCurrency, ToCurrency = toCurrency };
            var response = await _apiClient.PostAsync<ApiResponse<CurrencyConversionResponseDto>>("api/financial/convert", request);

            if (response?.Success == true)
            {
                ViewBag.OriginalAmount = response.Data.OriginalAmount;
                ViewBag.FromCurrency = response.Data.FromCurrency;
                ViewBag.ToCurrency = response.Data.ToCurrency;
                ViewBag.ConvertedAmount = response.Data.ConvertedAmount;
                ViewBag.ExchangeRate = response.Data.ExchangeRate;
                ViewBag.Timestamp = response.Data.Timestamp;
            }
            else
            {
                ViewBag.Error = response?.Message ?? "Conversion failed";
            }
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetUSDtoZARRate()
        {
            var response = await _apiClient.GetAsync<ApiResponse<Dictionary<string, decimal>>>("api/financial/rates?baseCurrency=USD");
            if (response?.Success == true && response.Data.ContainsKey("ZAR"))
            {
                return Json(new { success = true, rate = response.Data["ZAR"], timestamp = DateTime.Now, fromCurrency = "USD", toCurrency = "ZAR" });
            }
            return Json(new { success = false, message = "Unable to fetch rate" });
        }

        public async Task<IActionResult> InvoiceCostCalculator(int? serviceRequestId)
        {
            var srResponse = await _apiClient.GetAsync<ApiResponse<List<ServiceRequestDto>>>("api/servicerequests");
            var serviceRequests = srResponse?.Data ?? new List<ServiceRequestDto>();
            ViewBag.ServiceRequests = serviceRequests;

            if (serviceRequestId.HasValue)
            {
                var selected = serviceRequests.FirstOrDefault(s => s.ServiceRequestId == serviceRequestId.Value);
                ViewBag.SelectedRequest = selected;
                if (selected != null)
                {
                    var convertResponse = await _apiClient.PostAsync<ApiResponse<CurrencyConversionResponseDto>>("api/financial/convert",
                        new CurrencyConversionRequestDto { Amount = selected.Cost, FromCurrency = selected.Currency, ToCurrency = "USD" });
                    if (convertResponse?.Success == true)
                        ViewBag.USDAmount = convertResponse.Data.ConvertedAmount;
                }
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CalculateConversion(int serviceRequestId, string targetCurrency)
        {
            var srResponse = await _apiClient.GetAsync<ApiResponse<ServiceRequestDto>>($"api/servicerequests/{serviceRequestId}");
            if (srResponse?.Success != true) return NotFound();
            var sr = srResponse.Data;

            var convertResponse = await _apiClient.PostAsync<ApiResponse<CurrencyConversionResponseDto>>("api/financial/convert",
                new CurrencyConversionRequestDto { Amount = sr.Cost, FromCurrency = sr.Currency, ToCurrency = targetCurrency });
            if (convertResponse?.Success == true)
            {
                return Json(new
                {
                    originalAmount = sr.Cost,
                    originalCurrency = sr.Currency,
                    targetCurrency,
                    convertedAmount = convertResponse.Data.ConvertedAmount,
                    description = sr.Description,
                    requestDate = sr.RequestDate.ToString("yyyy-MM-dd")
                });
            }
            return BadRequest("Conversion failed");
        }

        public async Task<IActionResult> GetLiveRates()
        {
            var response = await _apiClient.GetAsync<ApiResponse<Dictionary<string, decimal>>>("api/financial/rates?baseCurrency=USD");
            return Json(response?.Data ?? new Dictionary<string, decimal>());
        }
    }
}
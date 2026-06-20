using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10291856EAPD7111FinalSub.Models.ApiDtos;
using ST10291856EAPD7111FinalSub.Services;

namespace ST10291856EAPD7111FinalSub.Controllers
{
    [Authorize]
    public class ContractsController : Controller
    {
        private readonly IApiClientService _apiClient;
        private readonly ILogger<ContractsController> _logger;

        public ContractsController(IApiClientService apiClient, ILogger<ContractsController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _apiClient.GetAsync<PagedApiResponse<ContractDto>>("api/contracts?pageSize=100");
            return View(response?.Data ?? new List<ContractDto>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var response = await _apiClient.GetAsync<ApiResponse<ContractDto>>($"api/contracts/{id}");
            if (response?.Success == true)
                return View(response.Data);
            TempData["Error"] = "Contract not found";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Create()
        {
            var clientsResponse = await _apiClient.GetAsync<ApiResponse<List<ClientDto>>>("api/clients");
            ViewBag.Clients = clientsResponse?.Data ?? new List<ClientDto>();
            return View(new ContractDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractDto contract)
        {
            var response = await _apiClient.PostAsync<ApiResponse<ContractDto>>("api/contracts", contract);
            if (response?.Success == true)
            {
                TempData["Success"] = $"Contract '{contract.ContractReference}' created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", response?.Message ?? "Failed to create contract");
            var clientsResponse = await _apiClient.GetAsync<ApiResponse<List<ClientDto>>>("api/clients");
            ViewBag.Clients = clientsResponse?.Data ?? new List<ClientDto>();
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveContract(int id)
        {
            var response = await _apiClient.PatchAsync<ApiResponse<ContractDto>>($"api/contracts/{id}/status", new { Status = "Active" });
            TempData[response?.Success == true ? "Success" : "Error"] = response?.Success == true ? "Contract approved!" : "Failed to approve contract";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeclineContract(int id)
        {
            var response = await _apiClient.PatchAsync<ApiResponse<ContractDto>>($"api/contracts/{id}/status", new { Status = "OnHold" });
            TempData[response?.Success == true ? "Success" : "Error"] = response?.Success == true ? "Contract declined!" : "Failed to decline contract";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> ExpiredContracts()
        {
            var expiredResponse = await _apiClient.GetAsync<ApiResponse<List<ContractDto>>>("api/contracts/expired");
            var expiringResponse = await _apiClient.GetAsync<ApiResponse<List<ContractDto>>>("api/contracts/expiring?daysThreshold=30");

            ViewBag.ExpiringContracts = expiringResponse?.Data ?? new List<ContractDto>();
            return View(expiredResponse?.Data ?? new List<ContractDto>());
        }

        public async Task<IActionResult> DownloadPDF(int id)
        {
            var contractResponse = await _apiClient.GetAsync<ApiResponse<ContractDto>>($"api/contracts/{id}");
            if (contractResponse?.Success != true || string.IsNullOrEmpty(contractResponse.Data.SignedAgreementPath))
            {
                TempData["Error"] = "No signed agreement available";
                return RedirectToAction(nameof(Details), new { id });
            }
            var pdfBytes = await _apiClient.GetFileAsync($"api/contracts/{id}/pdf");
            if (pdfBytes == null)
            {
                TempData["Error"] = "File not found";
                return RedirectToAction(nameof(Details), new { id });
            }
            return File(pdfBytes, "application/pdf", $"contract_{id}.pdf");
        }
    }
}
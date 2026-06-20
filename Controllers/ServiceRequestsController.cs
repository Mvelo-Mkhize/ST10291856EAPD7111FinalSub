using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10291856EAPD7111FinalSub.Models.ApiDtos;
using ST10291856EAPD7111FinalSub.Services;

namespace ST10291856EAPD7111FinalSub.Controllers
{
    [Authorize]
    public class ServiceRequestsController : Controller
    {
        private readonly IApiClientService _apiClient;
        private readonly ILogger<ServiceRequestsController> _logger;

        public ServiceRequestsController(IApiClientService apiClient, ILogger<ServiceRequestsController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _apiClient.GetAsync<ApiResponse<List<ServiceRequestDto>>>("api/servicerequests");
                if (response?.Success == true)
                    return View(response.Data ?? new List<ServiceRequestDto>());

                TempData["Error"] = response?.Message ?? "Unable to load service requests";
                return View(new List<ServiceRequestDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading service requests");
                TempData["Error"] = "Unable to connect to the API service.";
                return View(new List<ServiceRequestDto>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var response = await _apiClient.GetAsync<ApiResponse<ServiceRequestDto>>($"api/servicerequests/{id}");
                if (response?.Success == true)
                    return View(response.Data);

                TempData["Error"] = "Service request not found";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading service request {id}");
                TempData["Error"] = "Unable to load service request details";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Create(int? contractId)
        {
            try
            {
                var contractsResponse = await _apiClient.GetAsync<ApiResponse<List<ContractDto>>>("api/contracts?status=Active");
                var activeContracts = (contractsResponse?.Success == true) ? contractsResponse.Data : new List<ContractDto>();
                ViewBag.ActiveContracts = activeContracts;
                ViewBag.SelectedContractId = contractId;
                return View(new ServiceRequestDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create form");
                TempData["Error"] = "Unable to load form";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestDto model)
        {
            try
            {
                var response = await _apiClient.PostAsync<ApiResponse<ServiceRequestDto>>("api/servicerequests", model);
                if (response?.Success == true)
                {
                    TempData["Success"] = "Service request created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", response?.Message ?? "Failed to create service request");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service request");
                ModelState.AddModelError("", "Unable to create service request. Please try again.");
            }
            var contractsResponse = await _apiClient.GetAsync<ApiResponse<List<ContractDto>>>("api/contracts?status=Active");
            ViewBag.ActiveContracts = contractsResponse?.Data ?? new List<ContractDto>();
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var response = await _apiClient.GetAsync<ApiResponse<ServiceRequestDto>>($"api/servicerequests/{id}");
                if (response?.Success == true && response.Data.Status == "Pending")
                {
                    var contractsResponse = await _apiClient.GetAsync<ApiResponse<List<ContractDto>>>("api/contracts?status=Active");
                    ViewBag.ActiveContracts = contractsResponse?.Data ?? new List<ContractDto>();
                    return View(response.Data);
                }
                TempData["Error"] = "Only pending service requests can be edited.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading edit for {id}");
                TempData["Error"] = "Unable to load service request for editing";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequestDto model)
        {
            try
            {
                var response = await _apiClient.PutAsync<ApiResponse<ServiceRequestDto>>($"api/servicerequests/{id}", model);
                if (response?.Success == true)
                {
                    TempData["Success"] = "Service request updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", response?.Message ?? "Failed to update service request");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service request");
                ModelState.AddModelError("", "Unable to update service request");
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _apiClient.GetAsync<ApiResponse<ServiceRequestDto>>($"api/servicerequests/{id}");
            if (response?.Success == true)
                return View(response.Data);

            TempData["Error"] = "Service request not found";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _apiClient.DeleteAsync($"api/servicerequests/{id}");
            if (success)
                TempData["Success"] = "Service request deleted successfully!";
            else
                TempData["Error"] = "Failed to delete service request";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ByContract(int contractId)
        {
            var contractResponse = await _apiClient.GetAsync<ApiResponse<ContractDto>>($"api/contracts/{contractId}");
            var requestsResponse = await _apiClient.GetAsync<ApiResponse<List<ServiceRequestDto>>>($"api/servicerequests/by-contract/{contractId}");
            ViewBag.Contract = contractResponse?.Data;
            return View(requestsResponse?.Data ?? new List<ServiceRequestDto>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var response = await _apiClient.PatchAsync<ApiResponse<ServiceRequestDto>>($"api/servicerequests/{id}/status", new { Status = status });
            return Json(new { success = response?.Success ?? false });
        }
    }
}
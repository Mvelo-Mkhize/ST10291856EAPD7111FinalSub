using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10291856EAPD7111FinalSub.Models.ApiDtos;
using ST10291856EAPD7111FinalSub.Services;

namespace ST10291856EAPD7111FinalSub.Controllers
{
    [Authorize]
    public class ClientsController : Controller
    {
        private readonly IApiClientService _apiClient;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(IApiClientService apiClient, ILogger<ClientsController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _apiClient.GetAsync<ApiResponse<List<ClientDto>>>("api/clients");
                return View(response?.Data ?? new List<ClientDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading clients index");
                TempData["Error"] = "Unable to connect to the API service.";
                return View(new List<ClientDto>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var response = await _apiClient.GetAsync<ApiResponse<ClientDto>>($"api/clients/{id}");
            if (response?.Success == true)
                return View(response.Data);
            TempData["Error"] = "Client not found";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientDto client)
        {
            var response = await _apiClient.PostAsync<ApiResponse<ClientDto>>("api/clients", client);
            if (response?.Success == true)
            {
                TempData["Success"] = $"Client '{client.CompanyName}' created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", response?.Message ?? "Failed to create client");
            return View(client);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _apiClient.GetAsync<ApiResponse<ClientDto>>($"api/clients/{id}");
            if (response?.Success == true)
                return View(response.Data);
            TempData["Error"] = "Client not found";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClientDto client)
        {
            var response = await _apiClient.PutAsync<ApiResponse<ClientDto>>($"api/clients/{id}", client);
            if (response?.Success == true)
            {
                TempData["Success"] = $"Client '{client.CompanyName}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", response?.Message ?? "Failed to update client");
            return View(client);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _apiClient.GetAsync<ApiResponse<ClientDto>>($"api/clients/{id}");
            if (response?.Success == true)
                return View(response.Data);
            TempData["Error"] = "Client not found";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _apiClient.DeleteAsync($"api/clients/{id}");
            TempData[success ? "Success" : "Error"] = success ? "Client deleted successfully!" : "Failed to delete client";
            return RedirectToAction(nameof(Index));
        }
    }
}
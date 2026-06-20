using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10291856EAPD7111FinalSub.Models.ApiDtos;
using ST10291856EAPD7111FinalSub.Services;

namespace ST10291856EAPD7111FinalSub.Controllers
{
    [AllowAnonymous]          
    public class HomeController : Controller
    {
        private readonly IApiClientService _apiClient;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IApiClientService apiClient, ILogger<HomeController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                try
                {
                    var response = await _apiClient.GetAsync<ApiResponse<DashboardData>>("api/dashboard");
                    if (response?.Success == true && response.Data != null)
                    {
                        ViewBag.TotalClients = response.Data.TotalClients;
                        ViewBag.ActiveContracts = response.Data.ActiveContracts;
                        ViewBag.ExpiredContractsCount = response.Data.ExpiredContracts;
                        ViewBag.PendingRequests = response.Data.PendingRequests;
                        ViewBag.ExpiringContracts = response.Data.ExpiringContracts;
                        ViewBag.RecentRequests = response.Data.RecentRequests;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading dashboard");
                    TempData["Error"] = "Unable to load dashboard data from API";
                }
            }

            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            return View();
        }

        [AllowAnonymous]
        public IActionResult Privacy() => View();

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10291856EAPD7111FinalSub.Models;
using ST10291856EAPD7111FinalSub.Services;
using System.Security.Claims;

namespace ST10291856EAPD7111FinalSub.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IApiClientService _apiClient;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IApiClientService apiClient, ILogger<AccountController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var authResponse = await _apiClient.LoginAsync(model.Username, model.Password);

                if (authResponse?.Success == true && !string.IsNullOrEmpty(authResponse.Token))
                {
                    HttpContext.Session.SetString("JwtToken", authResponse.Token);
                    HttpContext.Session.SetString("Username", authResponse.Username ?? model.Username);
                    HttpContext.Session.SetString("UserRole", authResponse.Role ?? "User");
                    _apiClient.SetToken(authResponse.Token);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, authResponse.Username ?? model.Username),
                        new Claim(ClaimTypes.Role, authResponse.Role ?? "User"),
                        new Claim("JwtToken", authResponse.Token)
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        principal,
                        new AuthenticationProperties
                        {
                            IsPersistent = model.RememberMe,
                            ExpiresUtc = authResponse.ExpiresAt
                        });

                    _logger.LogInformation($"User '{authResponse.Username}' logged in successfully");
                    TempData["Success"] = $"Welcome back, {authResponse.Username}!";
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", authResponse?.Message ?? "Invalid username or password");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error");
                ModelState.AddModelError("", "Unable to connect to authentication service. Please try again.");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var authResponse = await _apiClient.RegisterAsync(
                    model.Username, model.Email, model.Password, model.Role);

                if (authResponse?.Success == true)
                {
                    TempData["Success"] = "Registration successful! You can now log in.";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError("", authResponse?.Message ?? "Registration failed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration error");
                ModelState.AddModelError("", "Unable to connect to authentication service. Please try again.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            _apiClient.ClearToken();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();
    }
}
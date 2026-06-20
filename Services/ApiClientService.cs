using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using ST10291856EAPD7111FinalSub.Models;

namespace ST10291856EAPD7111FinalSub.Services
{
    public interface IApiClientService
    {
        Task<T?> GetAsync<T>(string endpoint);
        Task<T?> PostAsync<T>(string endpoint, object data);
        Task<T?> PutAsync<T>(string endpoint, object data);
        Task<T?> PatchAsync<T>(string endpoint, object data);
        Task<bool> DeleteAsync(string endpoint);
        Task<AuthResponse?> LoginAsync(string username, string password);
        Task<AuthResponse?> RegisterAsync(string username, string email, string password, string role = "User");
        Task<byte[]?> GetFileAsync(string endpoint);
        void SetToken(string token);
        void ClearToken();
    }

    public class ApiClientService : IApiClientService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApiClientService> _logger;

        public ApiClientService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            ILogger<ApiClientService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient("GLMSApi");
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                using var client = CreateClient();
                var response = await client.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning($"GET {endpoint} failed: {ex.StatusCode}");
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling GET {endpoint}");
                return default;
            }
        }

        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            try
            {
                using var client = CreateClient();
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"POST {endpoint} returned {response.StatusCode}");
                    return JsonConvert.DeserializeObject<T>(responseContent);
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling POST {endpoint}");
                return default;
            }
        }

        public async Task<T?> PutAsync<T>(string endpoint, object data)
        {
            try
            {
                using var client = CreateClient();
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"PUT {endpoint} returned {response.StatusCode}");
                    return default;
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling PUT {endpoint}");
                return default;
            }
        }

        public async Task<T?> PatchAsync<T>(string endpoint, object data)
        {
            try
            {
                using var client = CreateClient();
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage(HttpMethod.Patch, endpoint) { Content = content };
                var response = await client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"PATCH {endpoint} returned {response.StatusCode}");
                    return default;
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling PATCH {endpoint}");
                return default;
            }
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                using var client = CreateClient();
                var response = await client.DeleteAsync(endpoint);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling DELETE {endpoint}");
                return false;
            }
        }

        public async Task<AuthResponse?> LoginAsync(string username, string password)
        {
            try
            {
                using var client = _httpClientFactory.CreateClient("GLMSApi");
                var loginData = new { Username = username, Password = password };
                var json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("api/auth/login", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AuthResponse>(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return null;
            }
        }

        public async Task<AuthResponse?> RegisterAsync(string username, string email, string password, string role = "User")
        {
            try
            {
                using var client = _httpClientFactory.CreateClient("GLMSApi");
                var registerData = new { Username = username, Email = email, Password = password, Role = role };
                var json = JsonConvert.SerializeObject(registerData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("api/auth/register", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AuthResponse>(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return null;
            }
        }

        public async Task<byte[]?> GetFileAsync(string endpoint)
        {
            try
            {
                using var client = CreateClient();
                var response = await client.GetAsync(endpoint);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error downloading file from {endpoint}");
                return null;
            }
        }

        public void SetToken(string token)
        {
            _httpContextAccessor.HttpContext?.Session.SetString("JwtToken", token);
        }

        public void ClearToken()
        {
            _httpContextAccessor.HttpContext?.Session.Remove("JwtToken");
            _httpContextAccessor.HttpContext?.Session.Remove("Username");
            _httpContextAccessor.HttpContext?.Session.Remove("UserRole");
        }
    }
}
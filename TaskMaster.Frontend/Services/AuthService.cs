using System.Net.Http;
using System.Net.Http.Json;
using TaskMaster.Frontend.Models;
using Blazored.LocalStorage;
using TaskMaster.Frontend.Constants;

namespace TaskMaster.Frontend.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        public async Task<AuthResponse> Login(LoginRequest credentials)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiConstants.ApiVersionPrefix + "Auth/login", credentials);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Authentication failed: {response.StatusCode} - {errorContent}");
            }

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (authResponse == null)
            {
                throw new InvalidOperationException("Authentication response cannot be null.");
            }
            if (authResponse.Token != null)
            {
                await _localStorage.SetItemAsync("authToken", authResponse.Token);
            }
            return authResponse;
        }

        public async Task Register(RegisterRequest userData)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiConstants.ApiVersionPrefix + "Auth/register", userData);
            response.EnsureSuccessStatusCode();
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
        }

        public async Task<string?> GetToken()
        {
            return await _localStorage.GetItemAsync<string>("authToken");
        }
    }
}
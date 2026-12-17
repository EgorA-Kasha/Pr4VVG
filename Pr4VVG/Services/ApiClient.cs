using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Pr4.Common.DTOs;
namespace Pr4VVG
{
    public class ApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            IncludeFields = true,
            PropertyNameCaseInsensitive = true
        };
        private static ApiClient _instance;
        private readonly HttpClient _httpClient;
        static public User? CurrentUser { get; set; }
        public string Token { get; set; }

        private ApiClient()
        {
            var baseUrl = Environment.GetEnvironmentVariable("PR4VVG_API_URL") ?? "http://localhost:5037/";
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public void SetToken(string token)
        {
            Token = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                string.IsNullOrEmpty(token) ? null : new AuthenticationHeaderValue("Bearer", token);
        }

        public void SetSession(string token, User user)
        {
            SetToken(token);
            CurrentUser = user;
        }

        public void Logout()
        {
            Token = null;
            CurrentUser = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public static ApiClient Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ApiClient();
                }
                return _instance;
            }
        }
        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;
            var body = await response.Content.ReadAsStringAsync();
            var message = string.IsNullOrWhiteSpace(body)
                ? $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase})"
                : body.Trim().Trim('"');
            throw new HttpRequestException(message);
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            await EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        }

        private static StringContent CreateJsonContent(object data)
        {
            var json = JsonSerializer.Serialize(data, data.GetType(), JsonOptions);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        public async Task<T> PostAsync<T>(string url, object data)
        {
            using (var content = CreateJsonContent(data))
            {
                var response = await _httpClient.PostAsync(url, content);
                await EnsureSuccessAsync(response);
                return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            }
        }

        public async Task PostAsync(string url, object data)
        {
            using (var content = CreateJsonContent(data))
            {
                var response = await _httpClient.PostAsync(url, content);
                await EnsureSuccessAsync(response);
            }
        }

        public async Task<T> PutAsync<T>(string url, object data)
        {
            using (var content = CreateJsonContent(data))
            {
                var response = await _httpClient.PutAsync(url, content);
                await EnsureSuccessAsync(response);
                return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            }
        }

        public async Task PutAsync(string url, object data)
        {
            using (var content = CreateJsonContent(data))
            {
                var response = await _httpClient.PutAsync(url, content);
                await EnsureSuccessAsync(response);
            }
        }

        public async Task<T> PatchAsync<T>(string url, object data)
        {
            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            using (var content = CreateJsonContent(data))
            {
                request.Content = content;
                var response = await _httpClient.SendAsync(request);
                await EnsureSuccessAsync(response);
                return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            }
        }

        public async Task PatchAsync(string url, object data)
        {
            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            using (var content = CreateJsonContent(data))
            {
                request.Content = content;
                var response = await _httpClient.SendAsync(request);
                await EnsureSuccessAsync(response);
            }
        }

        public async Task DeleteAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            await EnsureSuccessAsync(response);
        }

        public async Task AddToCartAsync(int productId, int delta = 1)
        {
            if (!CurrentUser.HasValue)
                throw new InvalidOperationException("Пользователь не авторизован");

            var userId = CurrentUser.Value.Id;
            var cart = await GetAsync<List<CartLine>>($"api/user/{userId}/cart") ?? new List<CartLine>();
            var currentCount = cart.Where(c => c.Product.Id == productId).Select(c => c.Count).FirstOrDefault();
            await PutAsync($"api/user/{userId}/cart/{productId}", new CartLineNew { Count = currentCount + delta });
        }
    }

    public class AuthResponse 
    { 
        public string Token { get; set; } 
    }
    public class UserLoginRegister 
    { 
        public string Login { get; set; } 
        public string Password { get; set; } 
    }
}
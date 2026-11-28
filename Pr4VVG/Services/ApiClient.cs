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
        private static ApiClient _instance;
        private readonly HttpClient _httpClient;
        static public User? CurrentUser { get; set; }
        public string Token { get; set; }

        private ApiClient()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5000/") };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
        public void SetSession(string token, User user)
        {
            Token = token;
            CurrentUser = user;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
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
        public async Task<T> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T> PostAsync<T>(string url, object data)
        {
            var response = await _httpClient.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task PostAsync(string url, object data)
        {
            var response = await _httpClient.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
        }

        public async Task<T> PutAsync<T>(string url, object data)
        {
            var response = await _httpClient.PutAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task PutAsync(string url, object data)
        {
            var response = await _httpClient.PutAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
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
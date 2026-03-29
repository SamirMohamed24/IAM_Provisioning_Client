using IAM.Provisioning.Client.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace IAM.Provisioning.Client.Services
{
    public class ProvisioningService
    {
        private readonly string _baseUrl;
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public ProvisioningService(string baseUrl, string apiKey)
        {
            _baseUrl = baseUrl;
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task ProcessBasicAsync(string filePath)
        {
            var users = await ReadUsersAsync(filePath);

            var payload = users.Select(u => new ProvisioningPayload
            {
                Name = u.GetFormattedFullName(),
                Department = u.Department,
                IsActive = u.IsActive,
                Email = u.GetFormattedEmail()
            }).ToList();

            await SendAsync("/basic", payload);
        }

        public async Task ProcessAdvancedAsync(string filePath)
        {
            var users = await ReadUsersAsync(filePath);

            var payload = users
                .Where(u => u.IsActive)
                .Select(u => new ProvisioningPayload
                {
                    Name = u.GetFormattedFullName(),
                    Department = u.Department,
                    IsActive = u.IsActive,
                    Email = u.GetFormattedEmail()
                })
                .ToList();

            _httpClient.DefaultRequestHeaders.Remove("X-Integration-Level");
            _httpClient.DefaultRequestHeaders.Add("X-Integration-Level", "Advanced");

            await SendAsync("/advanced", payload);
        }

        public async Task<List<UserRecord>> ReadUsersAsync(string filePath)
        {
            var json = await File.ReadAllTextAsync(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<UserRecord>>(json, options)
                   ?? new List<UserRecord>();
        }

        private async Task SendAsync(string endpoint, List<ProvisioningPayload> payload)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(payload, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}{endpoint}", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Status: {(int)response.StatusCode} {response.StatusCode}");
            Console.WriteLine(responseBody);
        }
    }
}
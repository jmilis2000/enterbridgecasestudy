using System.Text.Json;

namespace EnterbridgeCaseStudy.Services
{
    public class ApiClient
    {
        private readonly HttpClient _client;
        public ApiClient(HttpClient httpClient)
        {
            _client = httpClient;
        }

        public async Task<List<Object>> GetProductsAsync()
        {
            var response = await _client.GetAsync("/products");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Object>>(content);
        }

        public async Task<string> GetStats()
        {
            var response = await _client.GetAsync("/api/stats");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<bool> CheckHealth()
        {
            var results = await _client.GetAsync("/api/health");
            return results.IsSuccessStatusCode;
        }
    }
}

using System.Net.Http.Json;
using MasterPolMAUI.Models;

namespace MasterPolMAUI.Services
{
    public class PartnerProductHistoryService
    {
        private readonly HttpClient _httpClient;

        private const string BaseUrl = "http://localhost:5116/api/Partners";

        public PartnerProductHistoryService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<PartnerProductHistoryDto>> GetHistoryAsync(
            int partnerId)
        {
            var response = await _httpClient.GetAsync(
                $"{BaseUrl}/{partnerId}/ProductsHistory");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    string.IsNullOrWhiteSpace(error)
                        ? "Не удалось загрузить историю реализации продукции."
                        : error);
            }

            return await response.Content
                .ReadFromJsonAsync<List<PartnerProductHistoryDto>>()
                ?? new List<PartnerProductHistoryDto>();
        }
    }
}
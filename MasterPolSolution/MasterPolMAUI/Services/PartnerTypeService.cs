using System.Net.Http.Json;
using MasterPolMAUI.Models;

namespace MasterPolMAUI.Services
{
    public class PartnerTypeService
    {
        private readonly HttpClient _httpClient;

        private const string BaseUrl = "http://localhost:5116/api/PartnerTypes";

        public PartnerTypeService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<PartnerTypeDto>> GetPartnerTypesAsync()
        {
            var response = await _httpClient.GetAsync(BaseUrl);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    string.IsNullOrWhiteSpace(error)
                        ? "Не удалось загрузить типы партнеров."
                        : error);
            }

            return await response.Content.ReadFromJsonAsync<List<PartnerTypeDto>>()
                ?? new List<PartnerTypeDto>();
        }
    }
}
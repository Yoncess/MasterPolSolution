using System.Net.Http.Json;
using MasterPolMAUI.Models;

namespace MasterPolMAUI.Services
{
    public class PartnerService
    {
        private readonly HttpClient _httpClient;

        private const string BaseUrl = "http://localhost:5116/api/Partners";

        public PartnerService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<PartnerDto>> GetPartnersAsync()
        {
            var response = await _httpClient.GetAsync(BaseUrl);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    string.IsNullOrWhiteSpace(error)
                        ? "Не удалось загрузить список партнеров."
                        : error);
            }

            return await response.Content.ReadFromJsonAsync<List<PartnerDto>>()
                ?? new List<PartnerDto>();
        }

        public async Task<PartnerDto?> GetPartnerByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    string.IsNullOrWhiteSpace(error)
                        ? "Не удалось загрузить данные партнера."
                        : error);
            }

            return await response.Content.ReadFromJsonAsync<PartnerDto>();
        }

        public async Task<string?> CreatePartnerAsync(PartnerCreateDto partner)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, partner);

            if (response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string?> UpdatePartnerAsync(PartnerUpdateDto partner)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"{BaseUrl}/{partner.Id}",
                partner);

            if (response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}
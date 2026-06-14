using System.Net.Http.Json;
using SmartLokalizator.DTOs;

namespace SmartLokalizator.Services;

public class ItemsApiService
{
    private readonly HttpClient _httpClient;

    public ItemsApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ItemSearchDTO>> SearchItemsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<ItemSearchDTO>();
        }

        var encodedQuery = Uri.EscapeDataString(query);

        return await _httpClient.GetFromJsonAsync<List<ItemSearchDTO>>(
            $"api/Items/search?query={encodedQuery}") ?? new List<ItemSearchDTO>();
    }
}
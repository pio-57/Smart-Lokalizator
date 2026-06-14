using SmartLokalizator.DTOs;
using System.Net.Http.Json;

namespace SmartLokalizator.Services;

public class ShelfItemsApiService
{
    private readonly HttpClient _httpClient;

    public ShelfItemsApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ItemDTO>> GetItemsForShelfAsync(int shelfId)
    {
        return await _httpClient.GetFromJsonAsync<List<ItemDTO>>(
            $"api/Items/shelf/{shelfId}") ?? new List<ItemDTO>();
    }

    public async Task AddItemAsync(string name, int shelfId)
    {
        var item = new CreateItemDTO
        {
            Name = name,
            ShelfId = shelfId
        };

        var response = await _httpClient.PostAsJsonAsync("api/Items", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateItemAsync(int itemId, string name, int shelfId)
    {
        var item = new ItemDTO
        {
            Id = itemId,
            Name = name,
            ShelfId = shelfId
        };

        var response = await _httpClient.PutAsJsonAsync($"api/Items/{itemId}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteItemAsync(int itemId)
    {
        var response = await _httpClient.DeleteAsync($"api/Items/{itemId}");
        response.EnsureSuccessStatusCode();
    }
}
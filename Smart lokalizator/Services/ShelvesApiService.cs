using System.Net.Http.Json;
using SmartLokalizator.DTOs;

namespace SmartLokalizator.Services;

public class ShelvesApiService
{
    private readonly HttpClient _httpClient;

    public ShelvesApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ShelfDTO>> GetShelvesForFurnitureAsync(int furnitureId)
    {
        return await _httpClient.GetFromJsonAsync<List<ShelfDTO>>(
            $"api/Shelves/furniture/{furnitureId}") ?? new List<ShelfDTO>();
    }

    public async Task AddShelfAsync(string name, int furnitureId)
    {
        var shelf = new CreateShelfDTO
        {
            Name = name,
            FurnitureId = furnitureId
        };

        var response = await _httpClient.PostAsJsonAsync("api/Shelves", shelf);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateShelfAsync(int shelfId, string name, int furnitureId)
    {
        var shelf = new ShelfDTO
        {
            Id = shelfId,
            Name = name,
            FurnitureId = furnitureId
        };

        var response = await _httpClient.PutAsJsonAsync($"api/Shelves/{shelfId}", shelf);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteShelfAsync(int shelfId)
    {
        var response = await _httpClient.DeleteAsync($"api/Shelves/{shelfId}");
        response.EnsureSuccessStatusCode();
    }
}
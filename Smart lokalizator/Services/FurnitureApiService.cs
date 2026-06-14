using SmartLokalizator.DTOs;
using System.Net.Http.Json;

namespace SmartLokalizator.Services;

public class FurnitureApiService
{
    private readonly HttpClient _httpClient;

    public FurnitureApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<FurnitureDTO>> GetFurnitureForRoomAsync(int roomId)
    {
        return await _httpClient.GetFromJsonAsync<List<FurnitureDTO>>(
            $"api/Furniture/room/{roomId}") ?? new List<FurnitureDTO>();
    }

    public async Task AddFurnitureAsync(string name, int roomId)
    {
        var furniture = new CreateFurnitureDTO
        {
            Name = name,
            RoomId = roomId
        };

        var response = await _httpClient.PostAsJsonAsync("api/Furniture", furniture);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateFurnitureAsync(int furnitureId, string name, int roomId)
    {
        var furniture = new FurnitureDTO
        {
            Id = furnitureId,
            Name = name,
            RoomId = roomId
        };

        var response = await _httpClient.PutAsJsonAsync($"api/Furniture/{furnitureId}", furniture);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteFurnitureAsync(int furnitureId)
    {
        var response = await _httpClient.DeleteAsync($"api/Furniture/{furnitureId}");
        response.EnsureSuccessStatusCode();
    }
}
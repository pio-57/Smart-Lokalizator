using System.Net.Http.Json;
using SmartLokalizator.DTOs;

namespace SmartLokalizator.Services;

public class RoomsApiService
{
    private readonly HttpClient _httpClient;

    public RoomsApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<RoomDTO>> GetRoomsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<RoomDTO>>("api/Rooms")
            ?? new List<RoomDTO>();
    }

    public async Task ShareRoomAsync(int roomId, string login)
    {
        var dto = new ShareRoomDTO
        {
            Login = login
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"api/Rooms/{roomId}/share",
            dto);

        response.EnsureSuccessStatusCode();
    }

    public async Task AddRoomAsync(string name)
    {
        var room = new CreateRoomDTO
        {
            Name = name
        };

        var response = await _httpClient.PostAsJsonAsync("api/Rooms", room);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteRoomAsync(int roomId)
    {
        var response = await _httpClient.DeleteAsync($"api/Rooms/{roomId}");
        response.EnsureSuccessStatusCode();
    }
}
using System.Net.Http.Json;
using SmartLokalizator.DTOs;

namespace SmartLokalizator.Services;

public class AuthApiService
{
    private readonly HttpClient _httpClient;
    private readonly AuthTokenService _authTokenService;

    public AuthApiService(HttpClient httpClient, AuthTokenService authTokenService)
    {
        _httpClient = httpClient;
        _authTokenService = authTokenService;
    }

    public async Task LoginAsync(string login, string password)
    {
        var dto = new LoginDTO
        {
            Login = login,
            Password = password
        };

        var response = await _httpClient.PostAsJsonAsync("api/Auth/login", dto);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadAsStringAsync();

        _authTokenService.Token = token.Trim('"');
    }

    public async Task RegisterAsync(string login, string password)
    {
        var dto = new RegisterDTO
        {
            Login = login,
            Password = password
        };

        var response = await _httpClient.PostAsJsonAsync("api/Auth/register", dto);
        response.EnsureSuccessStatusCode();
    }
}
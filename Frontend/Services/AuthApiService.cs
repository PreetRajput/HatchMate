using models.Dtos.GitHubDtos;
using models.Dtos.UserDtos;
using System.Net.Http.Json;

namespace MauiApp1.Services;

public class AuthApiService(HttpClient httpClient)
{
    public async Task<UserAuthResponseDto?> GetTokenAsync(GitHubCodeDto code)
    {
        using var response = await httpClient.PostAsJsonAsync("api/auth/github-login", code);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserAuthResponseDto>();
    }
}

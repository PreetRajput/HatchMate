using MauiApp1.BaseClass;
using MauiApp1.Interfaces;
using models.Dtos.GitHubDtos;
using models.Dtos.UserDtos;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiApp1.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;
        private IPopupService _popUp;
        public AuthApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _popUp = AppService.GetService<IPopupService>();
        }

        public async Task<UserAuthResponseDto?> GetTokenAsync(GitHubCodeDto code)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/github-login", code);
                var content = await response.Content.ReadFromJsonAsync<UserAuthResponseDto>();
                if (!response.IsSuccessStatusCode)
                {
                    await _popUp.OpenUserAddedPopUp("Unhandled Exception", $"[AuthApiService] GetTokenAsync getToken one failed: {(int)response.StatusCode} {content}");
                    return null;
                }

                return content;
            }
            catch (Exception ex)
            {
                await _popUp.OpenUserAddedPopUp("Unhandled Exception", ex.ToString());
                return null;
            }
        }
    }
}

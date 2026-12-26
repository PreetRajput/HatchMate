using MauiApp1.BaseClass;
using MauiApp1.Interfaces;
using models.Dtos.GitHubDtos;
using models.Dtos.UserDtos;
using System;
using System.Diagnostics;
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
                    Debug.WriteLine($"[AuthApiService] GitHub token exchange failed: {(int)response.StatusCode} {content}");
                    await _popUp.OpenUserAddedPopUp("GitHub sign-in was rejected. Please try again.", "Sign-in failed");
                    return null;
                }

                return content;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AuthApiService] Token exchange exception: {ex}");
                await _popUp.OpenUserAddedPopUp("We couldn’t complete sign-in right now. Check your connection and try again.", "Sign-in unavailable");
                return null;
            }
        }
    }
}

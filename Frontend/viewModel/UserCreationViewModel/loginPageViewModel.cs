using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.BaseClass;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.GitHubDtos;
using models.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiApp1.viewModel
{
    public partial class loginPageViewModel: ObservableObject
    {
        [ObservableProperty]
        string loginBtnText = "Login";
        private IPopupService _popUp;

        private bool CanClick = true;
        public bool canClick 
        { 
            get
            {
                return CanClick;
            }
            set
            {
                SetProperty(ref CanClick, value);
            }
        }

        private readonly AuthApiService _authApiService;
        private readonly ApiService _apiService;

        public loginPageViewModel(AuthApiService authApiService, ApiService apiService)
        {
            _authApiService = authApiService;
            _apiService = apiService;
            _popUp = AppService.GetService<IPopupService>();

        }

        [RelayCommand(CanExecute = nameof(canClick))]
        public async Task loginClicked()
        {
            try
            {
                // Fetch GitHub OAuth config from backend
                var config = await _apiService.GetAsync();
                
                if (config == null)
                {
                    await _popUp.OpenUserAddedPopUp("We couldn’t load the sign-in configuration. Make sure the API is running and try again.", "Sign-in unavailable");
                    return;
                }

                var authUrl = new Uri(config.AuthUrl);
                var callbackUrl = new Uri(config.RedirectUri);

                var result = await WebAuthenticator.AuthenticateAsync(authUrl, callbackUrl);

                canClick = false;
                LoginBtnText = "Processing...";

                if (result.Properties.TryGetValue("code", out var code))
                {
                                   
                    GitHubCodeDto dto = new GitHubCodeDto { code = code };
                    
                    // Exchange the one-time code and issue the HatchMate token server-side.
                    UserAuthResponseDto? check = await _authApiService.GetTokenAsync(dto);
                    if (check != null)
                    {
                        await SecureStorage.SetAsync("auth_token", check.Token);
                        if (check.IsNewUser)
                        {
                            var page = ((App)Application.Current).Services.GetRequiredService<SignupPage>();
                            await Application.Current.MainPage.Navigation.PushAsync(page);
                        }
                        else
                        {
                            Application.Current.MainPage = new AppShell();
                        }
                    }
                    else
                    {
                        await _popUp.OpenUserAddedPopUp("The server did not return a valid sign-in token. Please try again.", "Sign-in failed");
                        canClick = true;
                        LoginBtnText = "Login";
                        return;
                    }
                }
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"[Login] Authentication cancelled: {ex}");
                await _popUp.OpenUserAddedPopUp("No worries — you can try again whenever you’re ready.", "Sign-in cancelled");
                canClick = true;
                LoginBtnText = "Login";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Login] Authentication failed: {ex}");
                await _popUp.OpenUserAddedPopUp("We couldn’t connect to sign you in. Check your network and try again.", "Sign-in failed");
                canClick = true;
                LoginBtnText = "Login";
            }
        }
    }
    }

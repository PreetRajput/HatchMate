using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

public partial class loginPageViewModel(AuthApiService auth, ApiService api, IPopupService feedback) : ObservableObject
{
    [ObservableProperty] private bool busy;
    [ObservableProperty] private string buttonText = "Continue with GitHub";

    [RelayCommand]
    private async Task LoginAsync()
    {
        try
        {
            Busy = true;
            bool retry;
            do
            {
                ButtonText = "Connecting to GitHub…";
                try
                {
                    var config = await api.GetAsync() ?? throw new InvalidOperationException();
                    WebAuthenticatorResult result;
                    try
                    {
                        result = await WebAuthenticator.AuthenticateAsync(new Uri(config.AuthUrl), new Uri(config.RedirectUri));
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }

                    if (!result.Properties.TryGetValue("code", out var code) || string.IsNullOrWhiteSpace(code))
                        throw new InvalidOperationException();

                    ButtonText = "Signing in…";
                    var response = await auth.GetTokenAsync(new models.Dtos.GitHubDtos.GitHubCodeDto { code = code });
                    if (string.IsNullOrWhiteSpace(response?.Token)) throw new InvalidOperationException();

                    await SecureStorage.SetAsync("auth_token", response.Token);
                    var app = (App)Application.Current!;
                    if (response.IsNewUser)
                        await app.Windows[0].Page!.Navigation.PushAsync(app.Services.GetRequiredService<SignupPage>());
                    else
                        app.Windows[0].Page = new AppShell();
                    return;
                }
                catch (Exception error)
                {
                    retry = await feedback.ErrorAsync(error, "Sign-in unavailable",
                        "We couldn’t finish signing in with GitHub. Please try again.", retry: true);
                }
            } while (retry);
        }
        finally
        {
            Busy = false;
            ButtonText = "Continue with GitHub";
        }
    }
}

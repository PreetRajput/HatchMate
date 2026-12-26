using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace MauiApp1.viewModel;

public partial class AppSettingsViewModel(ApiService api, IPopupService feedback, ILogger<AppSettingsViewModel> logger)
    : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Initial))]
    private string name = "HatchMate";

    public bool Loaded { get; private set; }
    public string Initial => StringInfo.GetNextTextElement(Name).ToUpperInvariant();
    public string Version => $"HatchMate for Android · v{AppInfo.Current.VersionString}";

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var summary = await api.GetDashboardAsync();
            if (!string.IsNullOrWhiteSpace(summary?.Username)) Name = summary.Username;
            Loaded = true;
        }
        catch (Exception error)
        {
            // The account must still be able to sign out offline.
            logger.LogWarning("Could not load the profile name ({ErrorType})", error.GetType().Name);
        }
    }

    [RelayCommand]
    private async Task LogOutAsync()
    {
        if (!await feedback.ShowAsync("Log out?", "You can sign back in with GitHub to see your companion and goals.", "Log out", "Stay signed in"))
            return;

        SecureStorage.Remove("auth_token");
        api.SetToken(null);
        var app = (App)Application.Current!;
        app.Windows[0].Page = new NavigationPage(app.Services.GetRequiredService<loginPage>());
    }
}

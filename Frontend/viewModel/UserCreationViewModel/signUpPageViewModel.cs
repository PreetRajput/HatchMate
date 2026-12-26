using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

public partial class signUpPageViewModel(UserDetailsInfoDto details, IPopupService feedback) : ObservableObject
{
    [ObservableProperty] private string usernameEntry = string.Empty;

    [RelayCommand]
    private async Task ContinueAsync()
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry))
        {
            await feedback.ShowAsync("What should we call you?", "Enter a name to continue.");
            return;
        }
        details.Username = UsernameEntry.Trim();
        var app = (App)Application.Current!;
        await app.Windows[0].Page!.Navigation.PushAsync(app.Services.GetRequiredService<chooseEgg>());
    }
}

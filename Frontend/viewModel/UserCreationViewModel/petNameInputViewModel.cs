using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

public partial class petNameInputViewModel(UserDetailsInfoDto details, IPopupService feedback) : ObservableObject
{
    [ObservableProperty] private string petName = string.Empty;
    public string Egg => details.Pet_Type?.ToLowerInvariant() + "_egg.png";

    [RelayCommand]
    private async Task HatchAsync()
    {
        if (string.IsNullOrWhiteSpace(PetName))
        {
            await feedback.ShowAsync("Almost ready!", "Enter a name for your companion before hatching.");
            return;
        }

        details.PetName = PetName.Trim();
        var app = (App)Application.Current!;
        await app.Windows[0].Page!.Navigation.PushAsync(app.Services.GetRequiredService<NewPage5>());
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

public partial class EggChoice(string type, string description) : ObservableObject
{
    public string Type { get; } = type;
    public string Name => Type + " Egg";
    public string Description { get; } = description;
    public string Image => Type.ToLowerInvariant() + "_egg.png";
    [ObservableProperty] private bool selected;
}

public partial class chooseEggViewModel(UserDetailsInfoDto details) : ObservableObject
{
    public EggChoice[] Eggs { get; } =
    [
        new("Sprout", "Calm, curious, and thrives on steady morning habits.") { Selected = true },
        new("Sunbeam", "Warm, upbeat, and cheers loudest when you finish tough tasks."),
        new("Cloud", "Dreamy, gentle, and loves quiet evening wind-down routines.")
    ];

    private EggChoice Choice => Eggs.First(egg => egg.Selected);
    public string ContinueText => $"Continue with {Choice.Name}";

    [RelayCommand]
    private void Select(EggChoice choice)
    {
        foreach (var egg in Eggs) egg.Selected = egg == choice;
        OnPropertyChanged(nameof(ContinueText));
    }

    [RelayCommand]
    private async Task ContinueAsync()
    {
        details.Pet_Type = Choice.Type;
        var app = (App)Application.Current!;
        await app.Windows[0].Page!.Navigation.PushAsync(app.Services.GetRequiredService<taskAddition>());
    }
}

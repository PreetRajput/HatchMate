using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

public partial class NewPage5ViewModel(ApiService api, CompanionSetup setup, IPopupService feedback) : ObservableObject
{
    [ObservableProperty] private bool busy;
    private bool petSaved;
    private List<HatchMate.Api.TaskItemDto>? savedGoals;
    public string Announcement => $"{setup.PetName} hatched!";

    [RelayCommand]
    private async Task StartAsync()
    {
        Busy = true;
        try
        {
            // Resume at the failed step so retrying a goal request does not create another pet.
            if (!petSaved)
            {
                setup.Pet_Level = 1;
                await api.PostUserAsync(setup);
                await api.PostPetAsync(setup);
                petSaved = true;
            }
            savedGoals ??= (await api.PostTaskAsync(setup))?.ToList() ?? throw new InvalidOperationException();
            if (setup.CompletedIndexes.Count > 0)
            {
                await api.UpdateTaskToCompletedAsync(new HatchMate.Api.TasksIdDto
                {
                    TaskIds = setup.CompletedIndexes.Select(i => savedGoals[i].Id).ToList(),
                    IsCompleted = true
                });
            }
            Application.Current!.Windows[0].Page = new AppShell();
        }
        catch (Exception error)
        {
            await feedback.ErrorAsync(error, "Couldn’t finish setup",
                "Your choices are still here. Tap Start growing to try again.");
        }
        finally { Busy = false; }
    }
}

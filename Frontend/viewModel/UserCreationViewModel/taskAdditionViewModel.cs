using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Interfaces;
using MauiApp1.Services;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

public partial class taskAdditionViewModel(CompanionSetup setup, IPopupService feedback)
{
    public ObservableCollection<GoalDraft> Goals { get; } = [new()];

    [RelayCommand]
    private void Add()
    {
        if (Goals.Count < 100) Goals.Add(new GoalDraft());
    }

    [RelayCommand]
    private void Remove(GoalDraft goal) => Goals.Remove(goal);

    [RelayCommand]
    private async Task SaveAsync()
    {
        var goals = Goals.Where(goal => !string.IsNullOrWhiteSpace(goal.Title)).ToList();
        if (goals.Count == 0 || Goals.Any(g => string.IsNullOrWhiteSpace(g.Title) &&
                                              (g.Completed || !string.IsNullOrWhiteSpace(g.Note))))
        {
            await feedback.ShowAsync("Give your goal a name", "Add a goal title before saving your rhythm.");
            return;
        }

        setup.Tasks = goals.Select(goal => goal.Text).ToList();
        setup.CompletedIndexes = Enumerable.Range(0, goals.Count).Where(i => goals[i].Completed).ToList();
        var app = (App)Application.Current!;
        await app.Windows[0].Page!.Navigation.PushAsync(app.Services.GetRequiredService<petNameInput>());
    }
}

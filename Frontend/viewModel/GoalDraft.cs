using CommunityToolkit.Mvvm.ComponentModel;
using models.Dtos.UserDtos;

namespace MauiApp1.viewModel;

// Keep the optional note in the existing plain-text task field so older clients can read it.
public partial class GoalDraft : ObservableObject
{
    [ObservableProperty] private string title = "";
    [ObservableProperty] private string note = "";
    [ObservableProperty] private bool completed;

    public string Text => string.IsNullOrWhiteSpace(Note) ? Title.Trim() : $"{Title.Trim()}\n{Note.Trim()}";
}

public sealed class CompanionSetup : UserDetailsInfoDto
{
    public List<int> CompletedIndexes { get; set; } = [];
}

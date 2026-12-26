using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HatchMate.Api;
using MauiApp1.Interfaces;
using MauiApp1.Services;

namespace MauiApp1.viewModel;

public partial class GoalRow : ObservableObject
{
    public Guid Id { get; init; }
    public string Title { get; init; } = "";
    public string Note { get; init; } = "";
    public bool Completed { get; init; }
    public bool HasNote => !string.IsNullOrWhiteSpace(Note);
    public string ToggleHint => Completed ? $"Reopen {Title}" : $"Complete {Title}";
    public string EditorTitle => Id == Guid.Empty ? "New goal" : "Editing goal";
    [ObservableProperty] private bool editing;
    [ObservableProperty] private GoalDraft draft = new();

    public static GoalRow From(TaskItemDto task)
    {
        var parts = (task.Task ?? "").Split('\n', 2);
        return new GoalRow
        {
            Id = task.Id,
            Title = parts[0],
            Note = parts.Length == 2 ? parts[1] : "",
            Completed = task.IsCompleted
        };
    }
}

public partial class GoalsViewModel(ApiService api, IPopupService feedback) : ObservableObject
{
    private const int PageSize = 20;
    private bool showingCompleted;
    private int pendingCount;
    private int completedCount;
    private bool hasMore;
    private bool estimated;
    private string CountSuffix => estimated ? "+" : "";

    public ObservableCollection<GoalRow> Rows { get; } = [];
    [ObservableProperty] private bool busy;
    [ObservableProperty] private bool failed;
    [ObservableProperty] private string companion = "HatchMate";
    [ObservableProperty] private string description = "Complete your daily goals to help your companion grow.";
    [ObservableProperty] private string streak = "";
    [ObservableProperty] private bool hasStreak;
    public bool Pending => !showingCompleted;
    public bool Completed => showingCompleted;
    public string PendingLabel => $"Pending ({pendingCount})";
    public string CompletedLabel => $"Completed ({completedCount}{CountSuffix})";
    public string ProgressLabel => $"{completedCount}{CountSuffix} of {pendingCount + completedCount}{CountSuffix} completed";
    public double Progress => (double)completedCount / Math.Max(1, completedCount + pendingCount);
    public bool CanLoadMore => showingCompleted && hasMore;
    public bool Empty => Rows.Count == 0 && !Busy && !Failed;
    public string EmptyText => Completed ? "Your completed goals will appear here." :
        pendingCount + completedCount > 0 ? "All caught up. Take a little breather." : "Plant your first small goal.";
    public bool CanAdd => !Failed && !Completed && !Rows.Any(row => row.Editing);

    partial void OnBusyChanged(bool value) => OnPropertyChanged(nameof(Empty));

    private void UpdateLabels()
    {
        foreach (var property in new[] { nameof(Pending), nameof(Completed), nameof(PendingLabel),
            nameof(CompletedLabel), nameof(Progress), nameof(ProgressLabel), nameof(CanLoadMore),
            nameof(Empty), nameof(EmptyText), nameof(CanAdd) })
            OnPropertyChanged(property);
    }

    [RelayCommand]
    private Task RefreshAsync() => LoadAsync(showingCompleted);

    [RelayCommand]
    private async Task FilterAsync(string filter)
    {
        var completed = filter == "completed";
        if (Busy || showingCompleted == completed) return;
        if (Rows.Any(row => row.Editing) &&
            !await feedback.ShowAsync("Discard your changes?", "The goal you’re editing hasn’t been saved.", "Discard", "Keep editing"))
            return;
        await LoadAsync(completed);
    }

    private async Task LoadAsync(bool completed)
    {
        Busy = true;
        try
        {
            do
            {
                try
                {
                    var pending = await api.RetrieveUserIncompleteTasksAsync() ?? [];
                    var summary = await api.GetDashboardAsync();
                    var page = completed || summary is null ? await api.RetrieveUserCompletedTasksAsync(0, PageSize) : null;
                    var pet = await api.GetPetAsync();
                    if (pet is not null)
                    {
                        Companion = $"{pet.PetName} · Lv {Math.Max(pet.Pet_Level, summary?.Level ?? 0)}";
                        Description = $"Complete your daily goals to keep {pet.PetName} energized and growing.";
                    }
                    Streak = $"{summary?.StreakDays} day streak";
                    HasStreak = summary?.StreakDays > 0;
                    pendingCount = pending.Count;
                    completedCount = summary?.CompletedCount ?? page?.Tasks.Count ?? 0;
                    estimated = summary is null && page?.HasMoreTask == true;
                    showingCompleted = completed;
                    hasMore = page?.HasMoreTask == true;
                    Rows.Clear();
                    foreach (var task in completed ? page!.Tasks : pending) Rows.Add(GoalRow.From(task));
                    Failed = false;
                    return;
                }
                catch (Exception error)
                {
                    Failed = true;
                    if (!await feedback.ErrorAsync(error, "Goals unavailable",
                        "We couldn’t refresh your goals. Please try again.", retry: true)) return;
                }
            } while (true);
        }
        finally
        {
            Busy = false;
            UpdateLabels();
        }
    }

    [RelayCommand]
    private async Task MoreAsync()
    {
        if (Busy || !CanLoadMore) return;
        Busy = true;
        try
        {
            var page = await api.RetrieveUserCompletedTasksAsync(Rows.Count, PageSize);
            foreach (var task in page.Tasks) Rows.Add(GoalRow.From(task));
            hasMore = page.HasMoreTask;
            if (estimated)
            {
                completedCount = Rows.Count;
                estimated = hasMore;
            }
            UpdateLabels();
        }
        catch (Exception error)
        {
            await feedback.ErrorAsync(error, "Goals unavailable", "Tap Load more to try again.");
        }
        finally { Busy = false; }
    }

    [RelayCommand]
    private void Add()
    {
        if (!CanAdd || Busy) return;
        Rows.Add(new GoalRow { Editing = true });
        UpdateLabels();
    }

    [RelayCommand]
    private void Edit(GoalRow row)
    {
        if (Busy || Rows.Any(item => item.Editing)) return;
        row.Draft = new GoalDraft { Title = row.Title, Note = row.Note };
        row.Editing = true;
        UpdateLabels();
    }

    [RelayCommand]
    private void Cancel(GoalRow row)
    {
        if (row.Id == Guid.Empty) Rows.Remove(row);
        else row.Editing = false;
        UpdateLabels();
    }

    [RelayCommand]
    private async Task SaveAsync(GoalRow row)
    {
        if (Busy) return;
        if (string.IsNullOrWhiteSpace(row.Draft.Title))
        {
            await feedback.ShowAsync("Give your goal a name", "Write one small thing you want to do.");
            return;
        }

        Busy = true;
        try
        {
            var text = row.Draft.Text;
            if (row.Id == Guid.Empty)
            {
                var saved = await api.PostTaskAsync(new() { Tasks = [text] });
                Rows[Rows.IndexOf(row)] = GoalRow.From(saved!.Single());
                pendingCount++;
            }
            else
            {
                await api.EditGoalAsync(row.Id, text);
                Rows[Rows.IndexOf(row)] = GoalRow.From(new TaskItemDto { Id = row.Id, Task = text, IsCompleted = row.Completed });
            }
            UpdateLabels();
        }
        catch (Exception error)
        {
            await feedback.ErrorAsync(error, "Goal not saved", "Your draft is still here. Tap Save to try again.");
        }
        finally { Busy = false; }
    }

    [RelayCommand]
    private async Task ToggleAsync(GoalRow row)
    {
        if (Busy || Rows.Any(item => item.Editing)) return;
        Busy = true;
        try
        {
            await api.UpdateTaskToCompletedAsync(new TasksIdDto { TaskIds = [row.Id], IsCompleted = !row.Completed });
            await LoadAsync(showingCompleted);
        }
        catch (Exception error)
        {
            await feedback.ErrorAsync(error, "Goal not updated", "Please try checking off your goal again.");
        }
        finally { Busy = false; }
    }

    [RelayCommand]
    private async Task DeleteAsync(GoalRow row)
    {
        if (Busy || !await feedback.ShowAsync("Delete goal?", row.Title, "Delete goal", "Keep goal")) return;
        Busy = true;
        try
        {
            await api.DeleteTaskAsync(row.Id);
            Rows.Remove(row);
            if (row.Completed) completedCount--;
            else pendingCount--;
            UpdateLabels();
        }
        catch (Exception error)
        {
            await feedback.ErrorAsync(error, "Goal not deleted", "We couldn’t remove that goal. Please try again.");
        }
        finally { Busy = false; }
    }
}

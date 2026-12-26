using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HatchMate.Api;
using MauiApp1.Interfaces;
using MauiApp1.Services;

namespace MauiApp1.viewModel;

public partial class PetViewModel(ApiService api, IPopupService feedback) : ObservableObject
{
    private string portrait = "garden_buddy.png";
    private List<EmoteInfoDto> emotes = [];

    [ObservableProperty] private string petName = "Your companion";
    [ObservableProperty] private string petImage = "garden_buddy.png";
    [ObservableProperty] private string subtitle = "";
    [ObservableProperty] private string status = "Idle breathing · Feeling cozy";
    [ObservableProperty] private string mood = "Cozy";
    [ObservableProperty] private string feeling = "Relaxed";
    [ObservableProperty] private string level = "";
    [ObservableProperty] private string energy = "";
    [ObservableProperty] private string tip = "";
    [ObservableProperty] private bool busy;
    [ObservableProperty] private bool failed;
    [ObservableProperty] private bool ready;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Busy = true;
        try
        {
            var pet = await api.GetPetAsync() ?? throw new InvalidOperationException();
            var summary = await api.GetDashboardAsync();
            var level = Math.Max(pet.Pet_Level, summary?.Level ?? 0);
            PetName = pet.PetName;
            Level = $"Lv {level}";
            Energy = summary is null ? "—" : $"{summary.Energy}%";
            Tip = $"Tap an emote to say hello, or finish a goal to boost {PetName}’s energy.";
            var type = pet.Pet_Type switch { "cow" => "Cow", "DragonWarrior" => "Dragon Warrior", _ => pet.Pet_Type };
            Subtitle = $"Level {level} · {type} Companion";
            portrait = pet.Pet_Type switch
            {
                "cow" => "c1.png",
                "DragonWarrior" => "dragon_warrior.png",
                _ => "garden_buddy.png"
            };
            PetImage = portrait;
            Ready = true;
            Failed = false;

            // Existing pets keep their unlocked, server-provided sprite sequences.
            if (pet.Pet_Type is "cow" or "DragonWarrior")
            {
                var unlocked = await api.GetAnimationAsync(new PetDto { Pet_Type = pet.Pet_Type, Pet_Level = level });
                emotes = unlocked?.ToList() ?? [];
            }
        }
        catch (Exception error)
        {
            Failed = true;
            await feedback.ErrorAsync(error, "Pet unavailable", "We couldn’t load your companion. Please try again.");
        }
        finally { Busy = false; }
    }

    public async Task ReactAsync(string action, CancellationToken token)
    {
        var (index, mood, feeling, status) = action switch
        {
            "Cheer" => (0, "Joyful", "Ready", "Cheering · You’ve got this!"),
            "Play" => (1, "Playful", "Excited", "Playing · Time for a bounce"),
            "Pet" => (2, "Loved", "Happy", "Cuddles · Feeling loved"),
            _ => (3, "Sleepy", "Resting", "Resting · Taking a breather")
        };
        Mood = mood;
        Feeling = feeling;
        Status = status;
        if (emotes.ElementAtOrDefault(index)?.Animation is { } frames)
        {
            foreach (var frame in frames)
            {
                token.ThrowIfCancellationRequested();
                PetImage = Path.GetFileName(frame);
                await Task.Delay(100, token);
            }
            PetImage = portrait;
        }
        await Task.Delay(2500, token);
        Status = "Idle breathing · Feeling cozy";
    }

    public void ResetPose()
    {
        Status = "Idle breathing · Feeling cozy";
        PetImage = portrait;
    }
}

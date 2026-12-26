using MauiApp1.viewModel;

namespace MauiApp1;

public partial class Pet : ContentPage
{
    private readonly PetViewModel model;
    private CancellationTokenSource? reaction;

    public Pet(PetViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = model = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (model.RefreshCommand.CanExecute(null)) model.RefreshCommand.Execute(null);
        CompanionMotion.Float(Buddy);
    }

    protected override void OnDisappearing()
    {
        StopReaction();
        Buddy.AbortAnimation("Float");
        base.OnDisappearing();
    }

    private void StopReaction()
    {
        reaction?.Cancel();
        reaction?.Dispose();
        reaction = null;
        Buddy.AbortAnimation("React");
        Buddy.Rotation = 0;
        Buddy.Scale = 1;
        model.ResetPose();
    }

    private async void OnReact(object? sender, EventArgs args)
    {
        if (sender is not Button { CommandParameter: string action }) return;
        StopReaction();
        reaction = new CancellationTokenSource();
        var token = reaction.Token;
        var (tilt, size) = action switch
        {
            "Cheer" => (6, 1.08),
            "Play" => (-12, 1.04),
            "Pet" => (4, 1.06),
            _ => (-5, .93)
        };
        var motion = new Animation
        {
            { 0, .4, new Animation(r => Buddy.Rotation = r, 0, tilt) },
            { .4, 1, new Animation(r => Buddy.Rotation = r, tilt, 0, Easing.SpringOut) },
            { 0, .4, new Animation(s => Buddy.Scale = s, 1, size) },
            { .4, 1, new Animation(s => Buddy.Scale = s, size, 1, Easing.SpringOut) }
        };
        motion.Commit(Buddy, "React", length: action == "Rest" ? 1400u : 640u);
        try { await model.ReactAsync(action, token); }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
    }
}

using MauiApp1.viewModel;

namespace MauiApp1;

public partial class Goals : ContentPage
{
    private bool initialized;

    public Goals(GoalsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnAddClicked(object? sender, EventArgs args)
    {
        // Scroll after the new editor has been measured.
        GoalScroll.Content.SizeChanged += ScrollToDraft;
    }

    private async void ScrollToDraft(object? sender, EventArgs args)
    {
        GoalScroll.Content.SizeChanged -= ScrollToDraft;
        await GoalScroll.ScrollToAsync(0, GoalScroll.ContentSize.Height, true);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is GoalsViewModel vm && !initialized)
        {
            initialized = true;
            vm.RefreshCommand.Execute(null);
        }
    }
}

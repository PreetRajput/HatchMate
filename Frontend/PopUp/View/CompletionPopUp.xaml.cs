using CommunityToolkit.Maui.Views;

namespace MauiApp1.PopUp.View;

public partial class CompletionPopUp : Popup
{
    public bool Accepted { get; private set; }

    public CompletionPopUp() => InitializeComponent();

    private async void OnAccept(object? sender, EventArgs args)
    {
        Accepted = true;
        await CloseAsync();
    }

    private async void OnDismiss(object? sender, EventArgs args) => await CloseAsync();
}

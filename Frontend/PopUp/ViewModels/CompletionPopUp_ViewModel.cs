namespace MauiApp1.PopUp.ViewModels;

public sealed record Feedback(string Title, string Message, string? Action, string Dismiss, bool Network)
{
    public bool HasAction => Action is not null;
    public string Icon => Network ? "disconnected.png" : "sparkles.png";
}

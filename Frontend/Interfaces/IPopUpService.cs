namespace MauiApp1.Interfaces;

public interface IPopupService
{
    Task<bool> ShowAsync(string title, string message, string? action = null, string dismiss = "Got it");
    Task<bool> ErrorAsync(Exception error, string title, string message, bool retry = false);
}

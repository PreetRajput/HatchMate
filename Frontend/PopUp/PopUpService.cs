using CommunityToolkit.Maui.Extensions;
using MauiApp1.Interfaces;
using MauiApp1.PopUp.View;
using MauiApp1.PopUp.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiApp1.PopUp;

public class PopUpService(ILogger<PopUpService> logger) : IPopupService
{
    public Task<bool> ShowAsync(string title, string message, string? action = null, string dismiss = "Got it") =>
        PresentAsync(new Feedback(title, message, action, dismiss, false));

    public Task<bool> ErrorAsync(Exception error, string title, string message, bool retry = false)
    {
        // API exceptions can contain response bodies, including tokens.
        logger.LogWarning("{Operation} ({ErrorType})", title, error.GetType().Name);
        var offline = error is HttpRequestException { StatusCode: null } or TimeoutException or TaskCanceledException;
        if (offline)
            message = "We couldn’t reach the HatchMate API. Check that it’s running and that your phone is on the same Wi-Fi, then try again.";
        return PresentAsync(new Feedback(title, message, retry ? "Try again" : null, "Got it", offline));
    }

    private static async Task<bool> PresentAsync(Feedback feedback)
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is null) return false;

        var dialog = new CompletionPopUp { BindingContext = feedback };
        await page.ShowPopupAsync(dialog, new CommunityToolkit.Maui.PopupOptions
        {
            Shape = null,
            Shadow = null,
            PageOverlayColor = Color.FromArgb("#6625213D")
        });
        return dialog.Accepted;
    }
}

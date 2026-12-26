using CommunityToolkit.Maui.Extensions;
using MauiApp1.BaseClass;
using MauiApp1.Interfaces;
using MauiApp1.PopUp.View;
using MauiApp1.PopUp.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;

namespace MauiApp1.PopUp
{
    public class PopUpService : IPopupService
    {
        public async Task OpenUserAddedPopUp(string Message, string Title)
        {
            try
            {
                var userMessage = Message;
                var userTitle = Title;

                // Keep stack traces in diagnostics, never in the user-facing surface.
                if (Title.Equals("Unhandled Exception", StringComparison.OrdinalIgnoreCase)
                    || Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                    || Message.Contains(" at ", StringComparison.Ordinal))
                {
                    Debug.WriteLine($"[HatchMate] {Title}: {Message}");
                    userTitle = "Couldn’t finish that";
                    userMessage = IsNetworkFailure(Message)
                        ? "We couldn’t reach the HatchMate API. Check that it is running and that your phone is on the same Wi-Fi, then try again."
                        : "Something got in the way. Please try again in a moment.";
                }

                var dialog = new CompletionPopUp();
                var vm = new CompletionPopUp_ViewModel
                {
                    Message = userMessage,
                    Title = userTitle
                };
                dialog.BindingContext = vm;
                await Application.Current.MainPage.ShowPopupAsync(dialog);
            }
            catch(Exception ex)
            {
                Debug.WriteLine($"[HatchMate] Unable to show feedback popup: {ex}");
            }
        }

        private static bool IsNetworkFailure(string message)
        {
            return message.Contains(nameof(HttpRequestException), StringComparison.OrdinalIgnoreCase)
                   || message.Contains("failed to connect", StringComparison.OrdinalIgnoreCase)
                   || message.Contains("connection", StringComparison.OrdinalIgnoreCase)
                   || message.Contains("localhost", StringComparison.OrdinalIgnoreCase);
        }
    }
}

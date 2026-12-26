using MauiApp1.Services;
using Microsoft.Extensions.Logging;

namespace MauiApp1;

public partial class App : Application
{
    private readonly ApiService api;
    private readonly ILogger<App> logger;
    public IServiceProvider Services { get; }

    public App(IServiceProvider services, ApiService api, ILogger<App> logger)
    {
        Services = services;
        this.api = api;
        this.logger = logger;
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var loading = new ContentPage
        {
            Content = new ActivityIndicator { IsRunning = true, VerticalOptions = LayoutOptions.Center }
        };
        var window = new Window(loading);
        loading.Loaded += OnLoaded;
        return window;

        async void OnLoaded(object? sender, EventArgs args)
        {
            loading.Loaded -= OnLoaded;
            var signedIn = false;
            try
            {
                signedIn = await api.InitializeFromStorageAsync();
            }
            catch (Exception error)
            {
                logger.LogWarning("Could not restore the sign-in session ({ErrorType})", error.GetType().Name);
            }
            window.Page = signedIn ? new AppShell() : new NavigationPage(Services.GetRequiredService<loginPage>());
        }
    }
}

using MauiApp1.viewModel;

namespace MauiApp1;

public partial class AppSettings : ContentPage
{
    public AppSettings(AppSettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AppSettingsViewModel model && !model.Loaded)
            model.LoadCommand.Execute(null);
    }
}

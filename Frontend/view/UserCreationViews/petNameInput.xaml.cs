using MauiApp1.viewModel;

namespace MauiApp1;

public partial class petNameInput : ContentPage
{
    public petNameInput(petNameInputViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CompanionMotion.Float(Artwork);
    }

    protected override void OnDisappearing()
    {
        Artwork.AbortAnimation("Float");
        base.OnDisappearing();
    }
}

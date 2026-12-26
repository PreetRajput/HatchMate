using MauiApp1.viewModel;

namespace MauiApp1;

public partial class NewPage5 : ContentPage
{
    public NewPage5(NewPage5ViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CompanionMotion.Reveal(Artwork);
    }

    protected override void OnDisappearing()
    {
        Artwork.AbortAnimation("Reveal");
        base.OnDisappearing();
    }
}

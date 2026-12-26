using MauiApp1.viewModel;

namespace MauiApp1;

public partial class taskAddition : ContentPage
{
    public taskAddition(taskAdditionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

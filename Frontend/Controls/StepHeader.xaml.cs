namespace MauiApp1;

public partial class StepHeader : ContentView
{
    public StepHeader() => InitializeComponent();

    public int Step
    {
        set
        {
            Caption.Text = $"Step {value} of 4";
            Segments.Clear();
            for (var i = 0; i < 4; i++)
            {
                Segments.Add(new BoxView
                {
                    HeightRequest = 6,
                    CornerRadius = 3,
                    Color = (Color)Application.Current!.Resources[i < value ? "Violet" : "Track"]
                }, i, 0);
            }
        }
    }
}

using System;

namespace OdevMaui;

public partial class RenkPage : ContentPage
{
    private readonly Random _random = new();

    public RenkPage()
    {
        InitializeComponent();

        redSlider.Value = 80;
        greenSlider.Value = 120;
        blueSlider.Value = 200;

        UpdateColor();
    }

    private void OnColorSliderChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateColor();
    }

    private void UpdateColor()
    {
        int r = (int)Math.Round(redSlider.Value);
        int g = (int)Math.Round(greenSlider.Value);
        int b = (int)Math.Round(blueSlider.Value);

        redLabel.Text = r.ToString();
        greenLabel.Text = g.ToString();
        blueLabel.Text = b.ToString();

        string hex = $"#{r:X2}{g:X2}{b:X2}";
        colorCodeLabel.Text = hex;

        rootGrid.BackgroundColor = Color.FromRgb(r, g, b);
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        string renkKodu = colorCodeLabel.Text;
        if (!string.IsNullOrWhiteSpace(renkKodu))
        {
            await Clipboard.SetTextAsync(renkKodu);
            await DisplayAlert("Kopyalandı", $"Renk kodu: {renkKodu}", "Tamam");
        }
    }

    private void OnRandomClicked(object sender, EventArgs e)
    {
        redSlider.Value = _random.Next(0, 256);
        greenSlider.Value = _random.Next(0, 256);
        blueSlider.Value = _random.Next(0, 256);
       
    }
}

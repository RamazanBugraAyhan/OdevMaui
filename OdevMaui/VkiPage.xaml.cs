using System;

namespace OdevMaui;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();

        weightSlider.Value = 70;
        heightSlider.Value = 170;

        weightEntry.Text = "70";
        heightEntry.Text = "170";

        UpdateBmi();
    }


    private void WeightSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        weightEntry.Text = e.NewValue.ToString("0.0"); 
        UpdateBmi();
    }

    private void HeightSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        heightEntry.Text = e.NewValue.ToString("0.0");
        UpdateBmi();
    }


    private void WeightEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (double.TryParse(weightEntry.Text, out double kg))
        {
            if (kg >= weightSlider.Minimum && kg <= weightSlider.Maximum)
                weightSlider.Value = kg;

            UpdateBmi();
        }
    }

    private void HeightEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (double.TryParse(heightEntry.Text, out double boy))
        {
            if (boy >= heightSlider.Minimum && boy <= heightSlider.Maximum)
                heightSlider.Value = boy;

            UpdateBmi();
        }
    }

    

    private void UpdateBmi()
    {
        if (!double.TryParse(weightEntry.Text, out double kg)) return;
        if (!double.TryParse(heightEntry.Text, out double boyCm)) return;

        weightLabel.Text = $"{ kg} kg";
        heightLabel.Text = $"{ boyCm} cm";

        double boyMetre = boyCm / 100.0;
        double vki = kg / (boyMetre * boyMetre);

        bmiValueLabel.Text = $"VKİ: {vki:F2}";

        string durum;

        if (vki < 16)
            durum = "İleri Düzeyde Zayıf";
        else if (vki < 17)
            durum = "Orta Düzeyde Zayıf";
        else if (vki < 18.5)
            durum = "Hafif Düzeyde Zayıf";
        else if (vki < 24.9)
            durum = "Normal Kilolu";
        else if (vki < 29.99)
            durum = "Fazla Kilolu";
        else if (vki < 34.99)
            durum = "1. Derece Obez";
        else if (vki < 39.99)
            durum = "2. Derece Obez";
        else
            durum = "Morbid Obez";

        bmiStatusLabel.Text = $"Durum: {durum}";
    }
}

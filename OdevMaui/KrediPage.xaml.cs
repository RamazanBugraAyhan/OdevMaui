using System;

namespace OdevMaui;

public partial class KrediPage : ContentPage
{
    public KrediPage()
    {
        InitializeComponent();
        termSlider.Value = 12;
    }

    private void termSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int term = (int)Math.Round(e.NewValue);
        termSlider.Value = term;
        termLabel.Text = $"{term} Ay";
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        if (creditTypePicker.SelectedIndex == -1)
        {
            await DisplayAlert("Hata", "Lütfen bir kredi türü seçin.", "Tamam");
            return;
        }

        if (!double.TryParse(amountEntry.Text, out double Tutar) || Tutar <= 0)
        {
            await DisplayAlert("Hata", "Geçerli bir kredi tutarı girin.", "Tamam");
            return;
        }

        if (!double.TryParse(rateEntry.Text, out double AylikOran) || AylikOran < 0)
        {
            await DisplayAlert("Hata", "Geçerli bir aylık faiz oranı girin.", "Tamam");
            return;
        }

        int Vade = (int)Math.Round(termSlider.Value);

        double KKDF = 0;
        double BSMV = 0;

        string kredi = creditTypePicker.SelectedItem.ToString().Trim();

        switch (kredi)
        {
            case "İhtiyaç Kredisi":
                KKDF = 0.15;   
                BSMV = 0.10;   
                break;

            case "Taşıt Kredisi":
                KKDF = 0.15;
                BSMV = 0.05;
                break;

            case "Konut Kredisi":
                KKDF = 0;
                BSMV = 0;
                break;

            case "Ticari Kredisi":
                KKDF = 0;
                BSMV = 0.05;
                break;
        }

       
        double brutFaiz = (AylikOran + (AylikOran * KKDF) + (AylikOran * BSMV)) / 100;

        
        if (brutFaiz == 0)
        {
            double taksit0 = Tutar / Vade;
            double toplam0 = Tutar;

            monthlyLabel.Text = $"Aylık Taksit: {taksit0:F2} TL";
            totalPaymentLabel.Text = $"Toplam Ödeme: {toplam0:F2} TL";
            totalInterestLabel.Text = $"Toplam Faiz: 0 TL";
            return;
        }

        
        double taksit =
            ((Math.Pow(1 + brutFaiz, Vade) * brutFaiz) /
            (Math.Pow(1 + brutFaiz, Vade) - 1)) * Tutar;

        double toplam = taksit * Vade;

        
        monthlyLabel.Text = $"Aylık Taksit: {taksit:F2} TL";
        totalPaymentLabel.Text = $"Toplam Ödeme: {toplam:F2} TL";
        totalInterestLabel.Text = $"Toplam Faiz: {(toplam - Tutar):F2} TL";
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Graphics;

namespace gokcemaui.ViewModels;

public partial class BmiCalculatorViewModel : BaseViewModel
{
    [ObservableProperty]
    private double weight = 70; 

    [ObservableProperty]
    private double height = 170; 

    [ObservableProperty]
    private double bmi; // VücutKitleİndeksiSonucu

    [ObservableProperty]
    private string bmiResult = string.Empty; 

    [ObservableProperty]
    private Color bmiResultColor = Colors.Transparent; 

    public BmiCalculatorViewModel()
    {
        CalculateBmi();
    }

    // Weight özelliği değiştiğinde bumetot otomatik olarak tetiklenir
    partial void OnWeightChanged(double value)
    {
        CalculateBmi();
    }

    // Height özelliği değiştiğinde bu metot otomatik olarak tetiklenir.
    partial void OnHeightChanged(double value)
    {
        CalculateBmi();
    }

    private void CalculateBmi()
    {
        // VKİ = Kilo / (BoyMetre* BoyMetre)
        if (Height == 0) return;

        double heightInMeters = Height / 100.0;
        Bmi = Weight / (heightInMeters * heightInMeters);

        UpdateBmiResult();
    }

    private void UpdateBmiResult()
    {
        if (Bmi < 18.5)
        {
            BmiResult = "Zayıf";
            BmiResultColor = Colors.Blue;
        }
        else if (Bmi < 24.9)
        {
            BmiResult = "Normal";
            BmiResultColor = Colors.Green;
        }
        else if (Bmi < 29.9)
        {
            BmiResult = "Fazla Kilolu";
            BmiResultColor = Colors.Orange;
        }
        else
        {
            BmiResult = "Obez";
            BmiResultColor = Colors.Red;
        }
    }
}
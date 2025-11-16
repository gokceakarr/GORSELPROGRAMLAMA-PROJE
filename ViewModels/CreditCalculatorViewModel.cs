using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace gokcemaui.ViewModels;

public partial class CreditCalculatorViewModel : BaseViewModel
{
    [ObservableProperty]
    private double amount;
     // Kredi Tutarı

    [ObservableProperty]
    private double interestRate; 
    // aylık Faiz Oranı

    [ObservableProperty]
    private int term = 12; 
    // Vade (Ay)

    [ObservableProperty]
    private string selectedCreditType = string.Empty; 

    [ObservableProperty]
    private double monthlyPayment;

    [ObservableProperty]
    private double totalPayment;

    [ObservableProperty]
    private double totalInterest;

    [ObservableProperty]
    private bool hasResult; 

    public ObservableCollection<string> CreditTypes { get; }

    public CreditCalculatorViewModel()
    {
        CreditTypes = new ObservableCollection<string>
        {
            "İhtiyaç Kredisi",
            "Taşıt Kredisi",
            "Konut Kredisi",
            "Ticari Kredi"
        };
        HasResult = false;
    }

    [RelayCommand]
    private async Task Calculate()
    {
        if (IsBusy) return;

        IsBusy = true;
        HasResult = false;

        try
        {
            // Validasyon
            if (Amount <= 0)
            {
                await Shell.Current.DisplayAlert("Hata", "Kredi tutarı 0'dan büyük olmalıdır.", "Tamam");
                return;
            }
            if (InterestRate <= 0)
            {
                await Shell.Current.DisplayAlert("Hata", "Aylık faiz oranı 0'dan büyük olmalıdır.", "Tamam");
                return;
            }
            if (string.IsNullOrEmpty(SelectedCreditType))
            {
                await Shell.Current.DisplayAlert("Hata", "Lütfen bir kredi türü seçin.", "Tamam");
                return;
            }


            double bsmvOrani = 0.0;
            double kkdfOrani = 0.0;

            switch (SelectedCreditType)
            {
                case "İhtiyaç Kredisi":
                    bsmvOrani = 0.10; // %10
                    kkdfOrani = 0.15; // %15
                    break;
                case "Konut Kredisi":
                    bsmvOrani = 0.0;  // %0
                    kkdfOrani = 0.0;  // %0
                    break;
                case "Taşıt Kredisi":
                    bsmvOrani = 0.05; // %5
                    kkdfOrani = 0.15; // %15
                    break;
                case "Ticari Kredi":
                    bsmvOrani = 0.05; // %5
                    kkdfOrani = 0.0;  // %0
                    break;
            }

            double aylikFaiz = InterestRate / 100.0; 
            
            double brutFaiz = aylikFaiz * (1 + bsmvOrani + kkdfOrani);

            int vadeAy = Term;
            
            var ustKisim = Amount * brutFaiz * Math.Pow(1 + brutFaiz, vadeAy);
            var altKisim = Math.Pow(1 + brutFaiz, vadeAy) - 1;

            if (altKisim == 0) // Faizsiz durum (veya paydayı 0 yapan nadir durumlar)
            {
                MonthlyPayment = Amount / vadeAy;
            }
            else
            {
                MonthlyPayment = ustKisim / altKisim;
            }
            
            // toplam sonuc hesabı
            TotalPayment = MonthlyPayment * vadeAy;
            TotalInterest = TotalPayment - Amount;
            
            HasResult = true;

        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hata", $"Hesaplama sırasında bir hata oluştu: {ex.Message}", "Tamam");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
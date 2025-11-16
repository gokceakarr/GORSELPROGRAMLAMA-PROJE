namespace gokcemaui;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        // Sayfaları navigasyon için kaydediyoruz
        Routing.RegisterRoute(nameof(Views.HomePage), typeof(Views.HomePage));
        // DÜZELTME: Hata buradaydı: 'ViewsFile' -> 'Views' OLMALI
        Routing.RegisterRoute(nameof(Views.CreditCalculatorPage), typeof(Views.CreditCalculatorPage)); 
        Routing.RegisterRoute(nameof(Views.BmiCalculatorPage), typeof(Views.BmiCalculatorPage));
        Routing.RegisterRoute(nameof(Views.ColorPickerPage), typeof(Views.ColorPickerPage));
    }
}
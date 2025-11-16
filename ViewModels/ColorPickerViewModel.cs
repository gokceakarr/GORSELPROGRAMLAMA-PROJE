using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;

namespace gokcemaui.ViewModels;

public partial class ColorPickerViewModel : BaseViewModel
{
    [ObservableProperty]
    private double red = 128; // Varsayılan orta değer

    [ObservableProperty]
    private double green = 128;

    [ObservableProperty]
    private double blue = 128;

    [ObservableProperty]
    private Color selectedColor = Colors.Transparent; 

    [ObservableProperty]
    private string hexCode = string.Empty; 

    private readonly Random _random = new();

    public ColorPickerViewModel()
    {
        UpdateColor(); 
    }

    partial void OnRedChanged(double value) => UpdateColor();
    partial void OnGreenChanged(double value) => UpdateColor();
    partial void OnBlueChanged(double value) => UpdateColor();

    private void UpdateColor()
    {
        SelectedColor = Color.FromRgb((int)Red, (int)Green, (int)Blue);
        
        // #RRGGBB formatına çevirir
        HexCode = SelectedColor.ToHex();
    }

    [RelayCommand]
    private void RandomColor()
    {
        // Rastgele değerler atar, bu atama On...Changed metotlarını tetikler
        Red = _random.Next(0, 256);
        Green = _random.Next(0, 256);
        Blue = _random.Next(0, 256);
    }

    [RelayCommand]
    private async Task CopyColor()
    {
        if (string.IsNullOrEmpty(HexCode)) return;

        // Kopyalama işlemi
        await Clipboard.SetTextAsync(HexCode);
        
        await Shell.Current.DisplayAlert("Kopyalandı", $"Renk kodu ({HexCode}) panoya kopyalandı.", "OK");
    }
}
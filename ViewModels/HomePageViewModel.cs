namespace gokcemaui.ViewModels;

public partial class HomePageViewModel : BaseViewModel
{
    public string StudentName { get; } = "Nur Gökçe Teke";
    public string StudentNumber { get; } = "23010310068";
    
    // Resim yolu: gokcemaui/Resources/Images/profile.png
    public string ProfileImage { get; } = "profile.png"; 

    public HomePageViewModel()
    {
        // Başlangıçta yapılacak bir işlem varsa buraya eklenebilir.
    }
}
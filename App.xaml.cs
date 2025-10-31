namespace pSarangoExamen;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Arranca en Login y habilita navegación PushAsync/PopAsync
        MainPage = new NavigationPage(new Views.Login());
    }
}

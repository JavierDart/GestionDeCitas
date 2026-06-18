using GestionCitasApp.Services;

namespace GestionCitasApp.Views;

public partial class HomePage : ContentPage
{
    private ApiService _api;
    public HomePage()
    {
        InitializeComponent();
        _api = new ApiService();
    }

    private async void OnTattoosClicked(object sender, EventArgs e)
    {

        var resultado = await _api.TestConexion();

        await DisplayAlert("Conexión", resultado, "OK");

    }

    private async void OnBookingClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Info", "Pantalla de citas", "OK");
    }
}

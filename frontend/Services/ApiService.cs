using System.Net.Http.Json;

namespace GestionCitasApp.Services;

public class ApiService
{
    private HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("http://192.168.1.45:7050/");
    }

    public async Task<string> TestConexion()
    {
        try
        {
            var response = await _httpClient.GetAsync("swagger");

            if (response.IsSuccessStatusCode)
                return "Conectado";
            else
                return "Error API";
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
}

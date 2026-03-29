using eRecipe.Shared.Models;
using System.Net.Http.Json;

namespace eRecipe.Client.Services;

public class WeatherForecastService
{
    private readonly HttpClient _http;

    public WeatherForecastService(HttpClient http)
    {
        _http = http;
    }

    public async Task<WeatherForecast[]?> GetForecastsAsync()
    {
        return await _http.GetFromJsonAsync<WeatherForecast[]>("api/weatherforecast");
    }
}

using System.Net;
using hellowrld2.DTOS;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers.block5_внешнийАПИ;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    // я прошу дать мне фабрику из того сервиса котрый я регал в програм.цс
    public WeatherController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet("{city}")]
    public async Task<ActionResult> GetWeather(string city)
    {
        var httpClient = _httpClientFactory.CreateClient();
        try
        {
            var response = await httpClient.GetAsync($"http://external-weather-service:8080/weather?city={city}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (response.StatusCode == HttpStatusCode.InternalServerError)
            {
                return StatusCode(500);
            }

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadFromJsonAsync<WeatherResponseDTO>();
                return Ok(content);
            }
        }
        catch (Exception)
        {
            return StatusCode(500);
        }

        return StatusCode(500);
    }
}
using System.Text.Json.Serialization;

namespace hellowrld2.DTOS;

public class WeatherResponseDTO
{
    [JsonPropertyName("city")] // Говорим: "Ищи в JSON ключ 'city' и клади его сюда"
    public string City { get; set; }

    [JsonPropertyName("temperature")]
    public double Temperature { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }
}
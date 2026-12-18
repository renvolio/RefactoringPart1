using System.Text.Json.Serialization;

namespace hellowrld2.DTOS.block4;

public class RefreshTokenDTO
{
    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; set; }
}
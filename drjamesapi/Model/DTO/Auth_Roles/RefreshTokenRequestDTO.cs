using System.Text.Json.Serialization;

namespace drjamesapi.Models.DTO.Auth_Roles
{

    public class RefreshTokenRequestDTO
    {
        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; }
        [JsonPropertyName("refreshToken")]
        public string RefreshToken { get; set; }
    }
}

using System.Net;
using System.Text.Json;
using drjamesapi.Services.IServices.ProductVerify;

namespace drjamesapi.Services.ProductVerify
{
    public class GeoIpService : IGeoIpService
    {
        private readonly HttpClient _http;
        private readonly string _urlTemplate;
        private readonly ILogger<GeoIpService> _logger;

        public GeoIpService(HttpClient http, IConfiguration config, ILogger<GeoIpService> logger)
        {
            _http = http;
            _logger = logger;
            // {ip} is replaced with the visitor IP. Response must contain "country" and "city".
            _urlTemplate = config["GeoIp:UrlTemplate"] ?? "";
            _http.Timeout = TimeSpan.FromSeconds(3);
        }

        public async Task<(string Country, string City)> LookupAsync(string? ip)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_urlTemplate) || !IPAddress.TryParse(ip, out var addr) || IsPrivate(addr))
                    return ("", "");

                var json = await _http.GetStringAsync(_urlTemplate.Replace("{ip}", Uri.EscapeDataString(addr.ToString())));
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                string Get(string name) =>
                    root.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() ?? "" : "";
                return (Get("country"), Get("city"));
            }
            catch (Exception ex)
            {
                _logger.LogWarning("GeoIpService : lookup failed for {Ip} - {Msg}", ip, ex.Message);
                return ("", "");
            }
        }

        private static bool IsPrivate(IPAddress a)
        {
            if (a.IsIPv4MappedToIPv6) a = a.MapToIPv4();
            if (IPAddress.IsLoopback(a) || a.IsIPv6LinkLocal || a.IsIPv6SiteLocal) return true;
            if (a.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork) return false;
            var b = a.GetAddressBytes();
            return b[0] == 10
                || (b[0] == 172 && b[1] >= 16 && b[1] <= 31)
                || (b[0] == 192 && b[1] == 168)
                || (b[0] == 169 && b[1] == 254);
        }
    }
}

namespace drjamesapi.Services.IServices.ProductVerify
{
    /// <summary>
    /// Best-effort IP to country / city lookup (replaces CommonClass.GetCountryByIP / GetCityByIP of the old site).
    /// Never throws - returns empty strings when the lookup is not possible.
    /// </summary>
    public interface IGeoIpService
    {
        Task<(string Country, string City)> LookupAsync(string? ip);
    }
}

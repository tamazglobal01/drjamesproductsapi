namespace drjamesapi.Model.ProductVerify
{
    /// <summary>
    /// Table main_url_master - maps the QR link code to a product code.
    /// </summary>
    public class MainUrlMaster
    {
        public int Id { get; set; }
        public string UrlCode { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
    }
}

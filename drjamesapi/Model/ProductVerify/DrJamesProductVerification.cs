namespace drjamesapi.Model.ProductVerify
{
    /// <summary>
    /// Table drjames_products_verification - one row per successful verification.
    /// </summary>
    public class DrJamesProductVerification
    {
        public int Id { get; set; }

        public string? SiteName { get; set; }

        public string Code { get; set; } = string.Empty;

        public string? VerifiedIp { get; set; }

        public DateTime? VerifiedOn { get; set; }

        public string? Country { get; set; }

        public string? City { get; set; }

        /// <summary>
        /// "Verified"
        /// </summary>
        public string? Status { get; set; }
    }
}

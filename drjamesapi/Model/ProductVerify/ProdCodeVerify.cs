namespace drjamesapi.Model.ProductVerify
{
    /// <summary>
    /// Table prod_code_verify - master list of product codes (PostgreSQL).
    /// Column / table names are mapped in ApplicationDbContext.
    /// </summary>
    public class ProdCodeVerify
    {
        public int Id { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        /// <summary>
        /// Active / Blocked / Deleted (null is treated as Active)
        /// </summary>
        public string? Status { get; set; }

        public DateTime? VerifiedOn { get; set; }

        public string? VerifiedLoc { get; set; }

        public string? VerifiedIp { get; set; }

        public string? SiteName { get; set; }

        public string? NewCode { get; set; }
    }
}

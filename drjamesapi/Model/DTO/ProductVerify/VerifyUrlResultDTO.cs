namespace drjamesapi.Model.DTO.ProductVerify
{
    public class VerifyUrlResultDTO
    {
        /// <summary>"success" | "unverified" | "blocked" | "error"</summary>
        public string Status { get; set; } = "unverified";
    }
}

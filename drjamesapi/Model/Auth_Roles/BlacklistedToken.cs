namespace drjamesapi.Models.Auth_Roles
{
    public class BlacklistedToken
    {
        /// <summary>
        /// Primary key
        /// </summary>
        public int Id {  get; set; }
        /// <summary>
        /// Token to be blacklisted
        /// </summary>
        public string Token {  get; set; } = string.Empty;
        /// <summary>
        /// Token blacklisted on
        /// </summary>
        public DateTime AddedOn {  get; set; } 
        /// <summary>
        /// Token blacklisted ip
        /// </summary>
        public string AddedIp {  get; set; } = string.Empty;
    }
}

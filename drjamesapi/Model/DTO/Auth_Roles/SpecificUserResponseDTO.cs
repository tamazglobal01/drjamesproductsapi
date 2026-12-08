namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// This DTO is responsible for handling the response specific users details
    /// </summary>
    public class SpecificUserResponseDTO
    {
        /// <summary>
        /// Global unique identifier of the user
        /// </summary>
        public string UserGuid { get; set; } = string.Empty;
        /// <summary>
        /// Name of the user
        /// </summary>
        public string UserName {  get; set; } = string.Empty;
        /// <summary>
        /// Users role name
        /// </summary>
        public string RoleName {  get; set; } = string.Empty;
        /// <summary>
        /// Users role id
        /// </summary>
        public int RoleId {  get; set; }
    }
}

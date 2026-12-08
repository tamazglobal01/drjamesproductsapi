using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// DTO for handling response of admin user
    /// </summary>
    public class AdminUserResponseDTO
    {
        /// <summary>
        /// User's Id (Key)
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// User's Login Id
        /// </summary> 
        public string UserId { get; set; } = string.Empty;
        /// <summary>
        /// User's Guid
        /// </summary> 
        public string UserGuid { get; set; } = string.Empty;
        /// <summary>
        /// User's name
        /// </summary>
        public string UserName { get; set; } = string.Empty;
        /// <summary>
        /// User's Role (Role Id)
        /// </summary> 
        public int UserRole { get; set; }
        public string? RoleName { get; set; }
        /// <summary>
        /// User's email address
        /// </summary> 
        public string EmailId { get; set; } = string.Empty;
        /// <summary>
        /// User's contact no
        /// </summary> 
        public string ContactNo { get; set; } = string.Empty;
        /// <summary>
        /// User's profile image
        /// </summary>
        public string ProfileImage { get; set; } = string.Empty;
        /// <summary>
        /// User Registered on
        /// </summary>
        public DateTime RegisteredOn { get; set; }
        /// <summary>
        /// User last login time
        /// </summary>
        public DateTime log_time { get; set; }
        /// <summary>
        /// User last login ip address
        /// </summary> 
        public string log_ip { get; set; } = string.Empty;
        /// <summary>
        /// User account status (Active/Blocked)
        /// </summary> 
        public string Status { get; set; } = string.Empty; 
        /// <summary>
        /// Users date of joining
        /// </summary>
        public string? DOJ { get; set; }
    }
}

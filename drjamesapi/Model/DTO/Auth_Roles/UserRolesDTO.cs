using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// This class(DTO) is used to pass from API body on UserRole addition
    /// </summary>
    public class UserRoleRequestDTO
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Max 50 characters allowed")]
        public string RoleName { get; set; }
    }

    /// <summary>
    /// This class(DTO) is used to pass from API body on UserRole updation
    /// </summary>
    public class UserRoleUpdateRequestDTO
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Max 50 characters allowed")]
        public string RoleName { get; set; }
    }

    /// <summary>
    /// This class(DTO) is used to pass from API body on UserRole updation
    /// </summary>
    public class UserRoleResponseDTO
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Max 50 characters allowed")]
        public string RoleName { get; set; }
        public DateTime AddedOn { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// This class(DTO) is used to pass from API body on PageGroup addition
    /// </summary>
    public class PageGroupRequestDTO
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Max 50 characters are allowed")]
        public string GroupName { get; set; }
        [Required]
        public string GroupIcon { get; set; } = string.Empty;
        [Required]
        [Range(0, 100, ErrorMessage = "Group order must be with 0 to 100")]
        public int GroupOrder { get; set; }
    }

    /// <summary>
    /// This class(DTO) is used to pass from API body on PageGroup updation
    /// </summary>
    public class PageGroupUpdateRequestDTO
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Max 50 characters are allowed")]
        public string GroupName { get; set; }
        [Required]
        public string GroupIcon { get; set; } = string.Empty;
        [Required]
        [Range(0, 100, ErrorMessage = "Group order must be with 0 to 100")]
        public int GroupOrder { get; set; }
    }

    /// <summary>
    /// This class(DTO) is used to send data on response body
    /// </summary>
    public class PageGroupResponseDTO
    {
        public string Id { get; set; }
        public string GroupName { get; set; }
        public string GroupIcon { get; set; } = string.Empty;
        public string GroupOrder { get; set; } = string.Empty;
        public DateTime AddedOn { get; set; }
    }


}

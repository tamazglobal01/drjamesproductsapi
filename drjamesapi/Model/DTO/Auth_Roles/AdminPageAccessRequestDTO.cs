using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    public class AdminPageAccessRequestDTO
    {
        [Required]
        public string PageUrl { get; set; } = string.Empty;
    }
}

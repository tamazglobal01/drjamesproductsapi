using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    public class AdminLoginRequestDTO
    {
        [Required]
        public string userName { get; set; }
        [Required]
        public string password { get; set; }
        public string KeepLogged { get; set; }
    }
}

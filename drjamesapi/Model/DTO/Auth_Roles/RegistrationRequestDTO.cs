using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    public class RegistrationRequestDTO
    {
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Field can't be empty")]
        [RegularExpression(@"(?=.*\d)(?=.*[@#$%^&+=_])(?=.*[A-Za-z]).{6,}", ErrorMessage = "Your password must be at least 6 characters long and contain at least 1 character and 1 number and 1 special character")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(2, ErrorMessage = "Max lenth should be 2")]
        public string UserRole { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(100, ErrorMessage = "Max lenth should be 100")]
        public string EmailId { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(15, ErrorMessage = "Max lenth should be 15")]
        public string ContactNo { get; set; }
    }
}

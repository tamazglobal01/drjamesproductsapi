using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.Auth_Roles
{
    public class CreateAdminPassword
    {
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage = "Password can't be empty")]
        [RegularExpression(@"(?=.*\d)(?=.*[@#$%^&+=_])(?=.*[A-Za-z]).{6,}", ErrorMessage = "Your password must be at least 6 characters long and contain at least 1 character and 1 number and 1 special character")]
        public string Password { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedBy { get; set; }
        public string AddedIP { get; set; }
    }
}

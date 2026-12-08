using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// DTO for handling reuest for change password of admin user
    /// </summary>
    public class AdminUserChangePasswordRequestDTO
    {
        /// <summary>
        /// User's account password
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [RegularExpression(@"(?=.*\d)(?=.*[@#$%^&+=_])(?=.*[A-Za-z]).{6,}", ErrorMessage = "Your password must be at least 6 characters long and contain at least 1 character and 1 number and 1 special character")]
        public string CurrentPassword { get; set; } = string.Empty;
        /// <summary>
        /// User's account new password
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [RegularExpression(@"(?=.*\d)(?=.*[@#$%^&+=_])(?=.*[A-Za-z]).{6,}", ErrorMessage = "Your password must be at least 6 characters long and contain at least 1 character and 1 number and 1 special character")]
        public string NewPassword { get; set; } = string.Empty;
    }
    /// <summary>
    /// DTO for handling reuest for change password of admin user by admin
    /// </summary>
    public class AdminUserChangePasswordRequestByAdminDTO
    {
        /// <summary>
        /// User's Id (Key)
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// User's account new password
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [RegularExpression(@"(?=.*\d)(?=.*[@#$%^&+=_])(?=.*[A-Za-z]).{6,}", ErrorMessage = "Your password must be at least 6 characters long and contain at least 1 character and 1 number and 1 special character")]
        public string NewPassword { get; set; } = string.Empty;
    }

}

using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// DTO for handling request to add new admin user
    /// </summary>
    public class AdminUserRequestDTO
    {
        /// <summary>
        /// User's Login Id
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserId { get; set; } = string.Empty;
        /// <summary>
        /// User's name
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserName { get; set; } = string.Empty;
        /// <summary>
        /// User's account password
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [RegularExpression(@"(?=.*\d)(?=.*[@#$%^&+=_])(?=.*[A-Za-z]).{6,}", ErrorMessage = "Your password must be at least 6 characters long and contain at least 1 character and 1 number and 1 special character")]
        public string Password { get; set; } = string.Empty;
        /// <summary>
        /// User's Role (Role Id)
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")] 
        public int UserRole { get; set; }
        /// <summary>
        /// User's email address
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(100, ErrorMessage = "Max lenth should be 100")]
        public string EmailId { get; set; } = string.Empty;
        /// <summary>
        /// User's contact no
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(15, ErrorMessage = "Max lenth should be 15")]
        public string ContactNo { get; set; } = string.Empty;
        public string? DOJ { get; set; } 
        /// <summary>
        /// User's profile image
        /// </summary>
        public IFormFile? ProfileImage { get; set; }
    }

    /// <summary>
    /// DTO for handling request to update admin user
    /// </summary>
    public class AdminUserUpdateRequestDTO
    {
        /// <summary>
        /// User's Id (Key)
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// User's Login Id
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserId { get; set; } = string.Empty;
        /// <summary>
        /// User's name
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserName { get; set; } = string.Empty; 
        /// <summary>
        /// User's Role (Role Id)
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]  
        public int UserRole { get; set; }
        /// <summary>
        /// User's email address
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(100, ErrorMessage = "Max lenth should be 100")]
        public string EmailId { get; set; } = string.Empty;
        /// <summary>
        /// User's contact no
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(15, ErrorMessage = "Max lenth should be 15")]
        public string ContactNo { get; set; } = string.Empty;
       
        public string? DOJ { get; set; } 
        /// <summary>
        /// User's profile image
        /// </summary>
        public IFormFile? ProfileImage { get; set; }
    }


    /// <summary>
    /// DTO for handling request to update admin user
    /// </summary>
    public class AdminUserProfileUpdateRequestDTO
    { 
        /// <summary>
        /// User's Login Id
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserId { get; set; } = string.Empty;
        /// <summary>
        /// User's name
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserName { get; set; } = string.Empty;
        /// <summary>
        /// User's Role (Role Id)
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        public int UserRole { get; set; }
        /// <summary>
        /// User's email address
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(100, ErrorMessage = "Max lenth should be 100")]
        public string EmailId { get; set; } = string.Empty;
        /// <summary>
        /// User's contact no
        /// </summary>
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(15, ErrorMessage = "Max lenth should be 15")]
        public string ContactNo { get; set; } = string.Empty;
       
        public string? DOJ { get; set; } 
        /// <summary>
        /// User's profile image
        /// </summary>
        public IFormFile? ProfileImage { get; set; }
    }

}

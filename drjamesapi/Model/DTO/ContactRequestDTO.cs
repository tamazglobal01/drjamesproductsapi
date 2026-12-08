using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Model.DTO
{
    public class ContactRequestDTO
    {
        /// <summary>The website has a single "Name" field and sends it here.</summary>
        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LastName { get; set; }

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Message { get; set; } = string.Empty;
    }
}

using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using drjamesapi.Data;
using drjamesapi.Helpers;
using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.Auth_Roles
{
    public class UserRoles
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Max 50 characters allowed")]
        public string RoleName { get; set; }
        [MaxLength(20, ErrorMessage = "Max 20 characters allowed")]
        public string Status { get; set; }
        public string AddedIP { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedBy { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
}

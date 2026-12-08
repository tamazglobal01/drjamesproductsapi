using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace drjamesapi.Models.Auth_Roles
{
    /// <summary>
    /// PageGroup 
    /// </summary>
    public class PageGroup
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string GroupName { get; set; }
        [Required]
        public string GroupIcon { get; set; } = string.Empty;
        public int GroupOrder { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedIp { get; set; }
        public string AddedBy { get; set; }
        [MaxLength(20)]
        public string Status { get; set; }
    }
}

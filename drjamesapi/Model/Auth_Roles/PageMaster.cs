using drjamesapi.Models.DTO;
using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.Auth_Roles
{
    /// <summary>
    /// PageMaster class
    /// </summary>
    public class PageMaster
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public int PageGroup { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Max length should be less than 50")]
        public string PageName { get; set; }
        [Required]
        public string PageLink { get; set; }
        [MaxLength(100, ErrorMessage = "Max character length 100")]
        public string PageDesc { get; set; }
        public bool ShowInMenu { get; set; } = false;
        public int PageOrder { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedIp { get; set; }
        public string AddedBy { get; set; }
        [MaxLength(20)]
        public string Status { get; set; }

    }



}

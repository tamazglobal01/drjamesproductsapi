using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.Auth_Roles
{
    /// <summary>
    /// 
    /// </summary>
    public class UserRolesAccess
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int PageId { get; set; } 
        public int PageGroupId { get; set; }
        public bool AddAccess { get; set; }
        public bool EditAccess { get; set; }
        public bool DeleteAccess { get; set; }
        public bool ViewAccess { get; set; }
        public bool DownloadAccess { get; set; }
        [MaxLength(20, ErrorMessage = "Max length 20")]
        public string Status { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedIp { get; set; }
        public string AddedBy { get; set; }
    }
}

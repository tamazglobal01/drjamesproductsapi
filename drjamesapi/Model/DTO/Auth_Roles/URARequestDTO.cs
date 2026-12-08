namespace drjamesapi.Models.DTO.Auth_Roles
{
    /// <summary>
    /// User role access request
    /// </summary>
    public class URARequestDTO
    {
        public int RoleId { get; set; }
        public int PageId { get; set; }
        public int PageGroupId { get; set; }
        public bool AddAccess { get; set; }
        public bool EditAccess { get; set; }
        public bool DeleteAccess { get; set; }
        public bool ViewAccess { get; set; }
        public bool DownloadAccess { get; set; }
    }

    /// <summary>
    /// User role response DTO
    /// </summary>
    public class URAResponseDTO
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
    }

}

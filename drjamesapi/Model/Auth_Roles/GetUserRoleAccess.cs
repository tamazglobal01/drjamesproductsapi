namespace drjamesapi.Models.Auth_Roles
{
    /// <summary>
    /// DTO class for handling stored procedure user role access.
    /// </summary>
    public class GetUserRoleAccess
    {
        public int RoleId { get; set; }
        public int PageGroupId { get; set; }
        public int PageId { get; set; }
        public string PageGroupName { get; set; }
        public string PageName { get; set; }
        public string PageLink { get; set; }
        public string PageDesc { get; set; }
        public string GroupIcon { get; set; }
        public int GroupOrder { get; set; }
        public bool ViewAccess { get; set; }
        public bool EditAccess { get; set; }
        public bool DeleteAccess { get; set; }
        public bool AddAccess { get; set; }
        public bool DownloadAccess { get; set; }
        public bool ShowInMenu { get; set; }

    }

    /// <summary>
    /// DTO class for handling page-level access response data transfer.
    /// </summary>
    public class PageLevelAccessResponseDTO
    {
        public int RoleId { get; set; }
        public int PageGroupId { get; set; }
        public int PageId { get; set; }
        public string PageGroupName { get; set; } = string.Empty;
        public string PageName { get; set; } = string.Empty;
        public string PageLink { get; set; } = string.Empty;
        public string? PageDesc { get; set; }
        public string? GroupIcon { get; set; }
        public int GroupOrder { get; set; }
        public bool ViewAccess { get; set; } = false;
        public bool EditAccess { get; set; } = false;
        public bool DeleteAccess { get; set; } = false;
        public bool AddAccess { get; set; } = false;
        public bool DownloadAccess { get; set; } = false;
        public bool ShowInMenu { get; set; } = false;

    }


}

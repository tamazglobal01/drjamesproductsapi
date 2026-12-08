namespace drjamesapi.Models.DTO.Auth_Roles
{

    public class GetMenuLinks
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
        public bool ShowInMenu { get; set; }
    }

    public class GetMenuLinksResponseDTO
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
        public bool ShowInMenu { get; set; }
    }
}

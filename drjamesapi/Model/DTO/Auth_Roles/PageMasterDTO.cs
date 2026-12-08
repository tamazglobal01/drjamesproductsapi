using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.DTO.Auth_Roles
{

    /// <summary>
    /// This class(DTO) is used to pass from API body on PageMaster addition
    /// </summary>
    public class PageMasterRequestDTO
    {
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
    }

    /// <summary>
    /// This class(DTO) is used to pass from API body on PageMaster addition
    /// </summary>
    public class PageMasterUpdateRequestDTO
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
    }

    /// <summary>
    /// This class(DTO) is used to pass from API body on PageMaster addition
    /// </summary>
    public class PageMasterResponseDTO
    {

        public int Id { get; set; }
        public int PageGroup { get; set; }
        public string PageGroupName { get; set; }
        public int GroupOrder { get; set; }
        public string GroupIcon { get; set; }
        public string PageName { get; set; }
        public string PageLink { get; set; }
        public string PageDesc { get; set; }
        public bool ShowInMenu { get; set; } = false;
        public int PageOrder { get; set; }
        public DateTime AddedOn { get; set; }
    }

}

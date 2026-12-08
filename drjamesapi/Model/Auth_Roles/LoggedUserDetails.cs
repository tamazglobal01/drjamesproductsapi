namespace drjamesapi.Models.Auth_Roles
{
    public class LoggedUserDetails
    {
        public int Id { get; set; }
        public string UserGuid { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string UserName { get; set; }
        public string LoginId { get; set; }
        public string EmailId { get; set; }
        public string ContactNo { get; set; }
        public string ImageUrl { get; set; }
        public string Status { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime LastLoggedOn { get; set; }
        public string LastLoggedIP { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.DTO;
using drjamesapi.Services.IServices;
using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Models.Auth_Roles
{
    public class AdminLogin
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserId { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(50, ErrorMessage = "Max lenth should be 50")]
        public string UserName { get; set; }
        //[Required(ErrorMessage = "Field can't be empty")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(2, ErrorMessage = "Max lenth should be 2")]
        public int UserRole { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(100, ErrorMessage = "Max lenth should be 100")]
        public string EmailId { get; set; }
        [Required(ErrorMessage = "Field can't be empty")]
        [MaxLength(15, ErrorMessage = "Max lenth should be 15")]
        public string ContactNo { get; set; }
        public string UserGuid { get; set; }
        public string Status { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedIP { get; set; }
        public string AddedBy { get; set; }
        public DateTime? log_time { get; set; }
        public string log_ip { get; set; }
        public DateTime reset_on { get; set; }
        public string reset_id { get; set; }
        public string ProfileImage { get; set; }
        public string? DOJ { get; set; }
          
    }
}

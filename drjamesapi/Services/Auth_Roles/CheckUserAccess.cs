
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using drjamesapi.Data;

using drjamesapi.Services.IServices.Auth_Roles;
using System.Data;
using System.Drawing;
using System.Security.Claims;
using static drjamesapi.Helpers.StaticVariables;
using Dapper;
using drjamesapi.Models.Auth_Roles;

namespace drjamesapi.Services.Auth_Roles
{
    /// <summary>
    /// CheckUserAccess service implementation
    /// </summary>
    public class CheckUserAccess : ICheckUserAccess
    {
        private readonly ApplicationDbContext _conn;
        private readonly IHttpContextAccessor _httpConext;
        private readonly string _connectionString;
        public CheckUserAccess(ApplicationDbContext conn, IHttpContextAccessor httpConext, IConfiguration configuration)
        {
            _conn = conn;
            _httpConext = httpConext;
            _connectionString = configuration.GetConnectionString("conAV");
        }

        public async Task<bool> CheckAdminUserAccess(string pageLink, accessType acType)
        {

            var role = _httpConext.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            int roleId = 0;
            int.TryParse(role, out roleId);
            if (roleId == 1)
            {
                return true;
            }
            //var param1 = new SqlParameter("RoleId", roleId);
            //var _access = await _conn.GetUserRoleAccess.FromSqlRaw($"execute dbo.GetUserRoleAccess @RoleId", param1).ToListAsync();

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RoleId", roleId);
                var menuLinks = await connection.QueryAsync<PageLevelAccessResponseDTO>(
                    "SELECT * FROM dbo.GetUserRoleAccess(@RoleId) ORDER BY GroupOrder, PageOrder",
                    parameters
                );

                var pageAccess = menuLinks.FirstOrDefault(x => x.PageLink.Trim().ToLower() == pageLink.Trim().ToLower());
                if (pageAccess == null)
                {
                    return false;
                } 

                switch (acType)
                {
                    case accessType.Add:
                        return pageAccess.AddAccess == true ? true : false;
                    case accessType.Edit:
                        return pageAccess.EditAccess == true ? true : false;
                    case accessType.Delete:
                        return pageAccess.DeleteAccess == true ? true : false;
                    case accessType.View:
                        return pageAccess.ViewAccess == true ? true : false;
                    case accessType.Download:
                        return pageAccess.DownloadAccess == true ? true : false;
                } 
            } 

            return false;
        }


    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using static drjamesapi.Helpers.ApiException;
using static drjamesapi.Helpers.StaticVariables;

namespace SoWeRentAPIs.Controllers.Auth_Roles
{
    /// <summary>
    /// This controller is used to manage user role access
    /// </summary>
    [Route("api/v1/access")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "auth_roles")]
    public class UserAccessController : ControllerBase
    {
        private readonly ApplicationDbContext _conn;
        private readonly ILogger<UserAccessController> _logger;
        private readonly IActionContextAccessor _accessor;
        private readonly IUserRoleAccess _userAccess;
        private readonly ICheckUserAccess _checkAccess;
        /// <summary>
        /// Controller cunstructor for service injection
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="logger"></param>
        /// <param name="accessor"></param>
        /// <param name="userAccess"></param>
        public UserAccessController(ApplicationDbContext conn, ILogger<UserAccessController> logger, IActionContextAccessor accessor, IUserRoleAccess userAccess, ICheckUserAccess checkAccess)
        {
            _conn = conn;
            _logger = logger;
            _accessor = accessor;
            _userAccess = userAccess;
            _checkAccess = checkAccess;
        }


        #region ManageRoleAccess

        /// <summary>
        /// Add page level access for role
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("page-access")]
        public async Task<ActionResult> AddPageLevelAccess([FromBody] URARequestDTO request)
        {

            bool _access = await _checkAccess.CheckAdminUserAccess("Manage-role-access/:roleId/:roleName", accessType.Add);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }

            if (!ModelState.IsValid)
            {
                ServerResult.ThrowMissingJSON();
            }
            var result = await _userAccess.AddOrUpdateUserRole(request);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                if (result.ResponseCode == 409)
                {
                    ServerResult.ThrowAlreadyExists(result.Message);
                }
                else if (result.ResponseCode == 404)
                {
                    ServerResult.ThrowDoesNotExist(result.Message);
                }
                else
                {
                    ServerResult.ThrowServerError(result.Message);
                }
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(201, result);
            }

        }

        /// <summary>
        /// Get all page level access status for roles
        /// </summary>
        /// <returns>All Page access atatus</returns>
        [HttpGet]
        [Route("page-access/{roleId}")]
        public async Task<ActionResult> GetRolesPageAccess(int roleId)
        {
            if (roleId == 0)
            {
                ServerResult.ThrowValidationError();
            }
            bool _access = await _checkAccess.CheckAdminUserAccess("Manage-role-access/:roleId/:roleName", accessType.View);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }

            

            var result = await _userAccess.GetUserRolePageAccess(roleId);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                if (result.ResponseCode == 409)
                {
                    ServerResult.ThrowAlreadyExists(result.Message);
                }
                else if (result.ResponseCode == 404)
                {
                    ServerResult.ThrowDoesNotExist(result.Message);
                }
                else
                {
                    ServerResult.ThrowServerError(result.Message);
                }
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }

        }

        /// <summary>
        /// Get role level menu links
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("menus")]
        public async Task<ActionResult> GetMenuLinks()
        {

            //bool _access = await _checkAccess.CheckAdminUserAccess("menus", accessType.View);
            //if (!_access)
            //{
            //    ServerResult.ThrowForbidden();
            //}

             
            var result = await _userAccess.RoleWiseMenuAccess();
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                if (result.ResponseCode == 409)
                {
                    ServerResult.ThrowAlreadyExists(result.Message);
                }
                else if (result.ResponseCode == 404)
                {
                    ServerResult.ThrowDoesNotExist(result.Message);
                }
                else
                {
                    ServerResult.ThrowServerError(result.Message);
                }
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }
        }

        /// <summary>
        /// Check if Role has action(Add/Edit/Delete/View/Download) access on page 
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("page-access-by-id/{pageId}")]
        public async Task<ActionResult> PageLevelActionAccess(int pageId)
        {

            if (pageId == 0)
            {
                ServerResult.ThrowValidationError();
            }
            var result = await _userAccess.CheckPagelevelAccess(pageId);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                if (result.ResponseCode == 409)
                {
                    ServerResult.ThrowAlreadyExists(result.Message);
                }
                else if (result.ResponseCode == 404)
                {
                    ServerResult.ThrowDoesNotExist(result.Message);
                }
                else
                {
                    ServerResult.ThrowServerError(result.Message);
                }
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }  
        }

        /// <summary>
        /// Check if Role has action(Add/Edit/Delete/View/Download) access on page 
        /// </summary>
        /// <param name="pageUrl"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("page-access-by-url/{pageUrl}")]
        public async Task<ActionResult> SpecificPageLevelActionAccess(string pageUrl)
        {

            if (string.IsNullOrEmpty(pageUrl))
            {
                ServerResult.ThrowValidationError();
            }
            var result = await _userAccess.CheckPagelevelAccessByPageUrl(pageUrl);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                if (result.ResponseCode == 409)
                {
                    ServerResult.ThrowAlreadyExists(result.Message);
                }
                else if (result.ResponseCode == 404)
                {
                    ServerResult.ThrowDoesNotExist(result.Message);
                }
                else
                {
                    ServerResult.ThrowServerError(result.Message);
                }
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }


        }

        /// <summary>
        /// Check if Role has action(Add/Edit/Delete/View/Download) access on page 
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("page-access-by-url")]
        public async Task<ActionResult> SpecificPageLevelActionAccess([FromBody] AdminPageAccessRequestDTO requestDTO)
        {

            if (!ModelState.IsValid)
            {
                ServerResult.ThrowValidationError();
            }
            var result = await _userAccess.CheckPagelevelAccessByPageUrl(requestDTO.PageUrl);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                if (result.ResponseCode == 409)
                {
                    ServerResult.ThrowAlreadyExists(result.Message);
                }
                else if (result.ResponseCode == 404)
                {
                    ServerResult.ThrowDoesNotExist(result.Message);
                }
                else
                {
                    ServerResult.ThrowServerError(result.Message);
                }
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }


        }


        #endregion
    }
}

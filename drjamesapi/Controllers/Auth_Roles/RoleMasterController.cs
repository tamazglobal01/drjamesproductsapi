using drjamesapi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using drjamesapi.Helpers;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using static drjamesapi.Helpers.ApiException;
using static drjamesapi.Helpers.StaticVariables;

namespace SoWeRentAPIs.Controllers.Auth_Roles
{
    /// <summary>
    /// This controller is used to manage user roles
    /// </summary>
    [Route("api/v1/access")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "auth_roles")]
    public class RoleMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _conn;
        private readonly ILogger<RoleMasterController> _logger;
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
        /// <param name="checkAccess"></param>
        public RoleMasterController(ApplicationDbContext conn, ILogger<RoleMasterController> logger, IActionContextAccessor accessor, IUserRoleAccess userAccess, ICheckUserAccess checkAccess)
        {
            _conn = conn;
            _logger = logger;
            _accessor = accessor;
            _userAccess = userAccess;
            _checkAccess = checkAccess;
        }

        #region UserRole
        /// <summary>
        /// Add a new user role
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Creation Status</returns>
        [HttpPost]
        [Route("role")]
        public async Task<ActionResult> AddUserRole([FromBody] UserRoleRequestDTO request)
        {

            bool _access = await _checkAccess.CheckAdminUserAccess("create-role", accessType.Add);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }


            if (!ModelState.IsValid)
            {
                ServerResult.ThrowMissingJSON();
            }
            var result = await _userAccess.AddUserRole(request);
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
        /// Update a specific user role
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("role")]
        public async Task<ActionResult> UpdateUserRole([FromBody] UserRoleUpdateRequestDTO request)
        {

            bool _access = await _checkAccess.CheckAdminUserAccess("create-role", accessType.Edit);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }

            if (!ModelState.IsValid)
            {
                ServerResult.ThrowMissingJSON();
            }
            var result = await _userAccess.UpdateUserRole(request);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }

        }

        /// <summary>
        /// Delete a specific user roles
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>Deletion Status</returns>
        [HttpDelete]
        [Route("role/{roleId}")]
        public async Task<ActionResult> DeleteUserRole(int roleId)
        {

            bool _access = await _checkAccess.CheckAdminUserAccess("create-role", accessType.Delete);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }

            if (roleId == 0)
            {
                ServerResult.ThrowMissingJSON();
            }
            var result = await _userAccess.DeleteUserRole(roleId);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }
            else if (!result.IsSuccess)
            {
                return StatusCode(500, result);
            }
            else
            {
                return StatusCode(200, result);
            }


        }

        /// <summary>
        /// Get specific user role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>UserRole Detail</returns>
        [HttpGet]
        [Route("role/{roleId}")]
        public async Task<ActionResult> GetUserRoleDetails(int roleId)
        {

            bool _access = await _checkAccess.CheckAdminUserAccess("create-role", accessType.View);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }

            if (roleId == 0)
            {
                ServerResult.ThrowMissingJSON();
            }
            var result = await _userAccess.GetUserRoleDetails(roleId);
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
        /// Get all user role
        /// </summary>
        /// <returns>User Role list</returns>
        [HttpGet]
        [Route("role")]
        public async Task<ActionResult> GetAllUserRole()
        {


            bool _access = await _checkAccess.CheckAdminUserAccess("create-role", accessType.View);
            if (!_access)
            {
                ServerResult.ThrowForbidden();
            }

            var result = await _userAccess.GetAllUserRole();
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

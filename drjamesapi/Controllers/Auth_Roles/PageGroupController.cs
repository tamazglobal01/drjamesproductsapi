using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using static drjamesapi.Helpers.ApiException;
using static drjamesapi.Helpers.StaticVariables;

namespace drjamesapi.Controllers.Auth_Roles
{
    /// <summary>
    /// This controller is used to manage page groups
    /// </summary>
    [Route("api/v1/access")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")] 
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "auth_roles")]
    public class PageGroupController : ControllerBase
    {
        private readonly ApplicationDbContext _conn;
        private readonly ILogger<PageGroupController> _logger;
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
        public PageGroupController(ApplicationDbContext conn, ILogger<PageGroupController> logger, IActionContextAccessor accessor, IUserRoleAccess userAccess, ICheckUserAccess checkAccess)
        {
            _conn = conn;
            _logger = logger;
            _accessor = accessor;
            _userAccess = userAccess;
            _checkAccess = checkAccess;
        }


        #region PageGroup

        /// <summary>
        /// Add a new page group
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Creation Status</returns>
        [HttpPost]
        [Route("page-group")]
        public async Task<ActionResult> AddPageGroup([FromBody] PageGroupRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-group", accessType.Add);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }

                var result = await _userAccess.AddPageGroup(request);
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
            catch (Exception ex)
            {
                ServerResult.ThrowServerError(ex.Message);
                return StatusCode(500, ex.Message);
            }

        }

        /// <summary>
        /// Update a specific page group
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("page-group")]
        public async Task<ActionResult> UpdatePageGroup([FromBody] PageGroupUpdateRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-group", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.UpdatePageGroup(request);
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
            catch (Exception ex)
            {
                ServerResult.ThrowServerError(ex.Message);
                return StatusCode(500, ex.Message);
            }

        }

        /// <summary>
        /// Delete a specific page group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns>Deletion Status</returns>
        [HttpDelete]
        [Route("page-group/{groupId}")]
        public async Task<ActionResult> DeletePageGroup(int groupId)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-group", accessType.Delete);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (groupId == 0)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.DeletePageGroup(groupId);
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
            catch (Exception ex)
            {
                ServerResult.ThrowServerError(ex.Message);
                return StatusCode(500, ex.Message);
            }

        }

        /// <summary>
        /// Get specific group details
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns>PageGroup Detail</returns>
        [HttpGet]
        [Route("page-group/{groupId}")]
        public async Task<ActionResult> GetPageGroupDetails(int groupId)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-group", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (groupId == 0)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.GetPageGroupDetails(groupId);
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
            catch (Exception ex)
            {
                ServerResult.ThrowServerError(ex.Message);
                return StatusCode(500, ex.Message);
            }

        }

        /// <summary>
        /// Get all page groups
        /// </summary>
        /// <returns>PageGroup list</returns>
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        [Route("page-group")]
        public async Task<ActionResult> GetAllPageGroup()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-group", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                var result = await _userAccess.GetAllPageGroup();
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
            catch (Exception ex)
            {
                ServerResult.ThrowServerError(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }
        #endregion
    }
}

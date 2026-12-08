using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    /// This controller is used to manage pages
    /// </summary>
    [Route("api/v1/access")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "auth_roles")]
    public class PageMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _conn;
        private readonly ILogger<PageMasterController> _logger;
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
        public PageMasterController(ApplicationDbContext conn, ILogger<PageMasterController> logger, IActionContextAccessor accessor, IUserRoleAccess userAccess, ICheckUserAccess checkAccess)
        {
            _conn = conn;
            _logger = logger;
            _accessor = accessor;
            _userAccess = userAccess;
            _checkAccess = checkAccess;
        }

        #region PageMaster
        /// <summary>
        /// Add a new page master
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Creation Status</returns>
        [HttpPost]
        [Route("page-master")]
        public async Task<ActionResult> AddPageMaster([FromBody] PageMasterRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-master", accessType.Add);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.AddPageMaster(request);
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
        /// Update a specific page master
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("page-master")]
        public async Task<ActionResult> UpdatePageMaster([FromBody] PageMasterUpdateRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-master", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.UpdatePageMaster(request);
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
        /// Delete a specific page master
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns>Deletion Status</returns>
        [HttpDelete]
        [Route("page-master/{pageId}")]
        public async Task<ActionResult> DeletePageMaster(int pageId)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-master", accessType.Delete);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                if (pageId == 0)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.DeletePageMaster(pageId);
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
        /// Get specific page details
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns>PageMaster Detail</returns>
        [HttpGet]
        [Route("page-master/{pageId}")]
        public async Task<ActionResult> GetPageMasterDetails(int pageId)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-master", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                if (pageId == 0)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userAccess.GetPageMasterDetails(pageId);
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
        /// Get all pages
        /// </summary>
        /// <returns>PageMaster list</returns>
        [HttpGet]
        [Route("page-master")]
        public async Task<ActionResult> GetAllPageMaster()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("page-master", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                var result = await _userAccess.GetAllPageMaster();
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

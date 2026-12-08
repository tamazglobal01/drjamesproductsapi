//using Azure.Core;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.Auth_Roles;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using static drjamesapi.Helpers.ApiException;
using static drjamesapi.Helpers.StaticVariables;

namespace SoWeRentAPIs.Controllers.Auth_Roles
{
    /// <summary>
    /// This controller is used to create auth related methods
    /// </summary>
    [Route("api/v1/auth")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "auth_roles")]
    public class UserManagmentController : ControllerBase
    {
        private readonly IUserManagement _userManagement;
        private readonly ICheckUserAccess _checkAccess;
        //private readonly ITokenBlacklistService _tokenBlacklistService;

        /// <summary>
        /// Controller constructor to inject services
        /// </summary>
        /// <param name="userManagement">IUserManagement service</param> 
        /// <param name="checkAccess">ICheckUserAccess service</param> 
        /// <param name="tokenBlacklistService">ITokenBlacklistService service</param> 
        public UserManagmentController(IUserManagement userManagement, ICheckUserAccess checkAccess)
        {
            _userManagement = userManagement;
            _checkAccess = checkAccess;
            //_tokenBlacklistService = tokenBlacklistService;
        }

        #region user management
        /// <summary>
        /// Add a new admin user
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Creation Status</returns>
        [HttpPost]
        [Route("add-user")]
        public async Task<ActionResult> AddNewUser([FromForm] AdminUserRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user/add", accessType.Add);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.AddNewAdminUser(request);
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
        /// Update a specific admin user details
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("update-user")]
        public async Task<ActionResult> UpdateUser([FromForm] AdminUserUpdateRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user/update/:id", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.UpdateAdminUser(request);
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
        /// Delete a specific admin user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>Deletion Status</returns>
        [HttpDelete]
        [Route("delete-user/{userId}")]
        public async Task<ActionResult> DeleteUser(int userId)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user", accessType.Delete);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                if (userId == 0)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.DeleteAdminUser(userId);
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
                    //if (result.Result != null)
                    //{
                    //    var userTokens = result.Result as List<UsersToken>;
                    //    if (userTokens != null)
                    //    {
                    //        foreach (var _token in userTokens)
                    //        {
                    //            await _tokenBlacklistService.AddToBlacklistAsync(_token.Token);
                    //        }
                    //    }

                    //}
                    result.Result = null;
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
        /// Get specific user details by id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("user/{userId}")]
        public async Task<ActionResult> GetUserById(int userId)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user/update/:id", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                if (userId == 0)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.GetAdminUserDetails(userId);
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
        /// Change password by admin
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("create-password")]
        public async Task<ActionResult> CreateNewPassword([FromBody] AdminUserChangePasswordRequestByAdminDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.CreateAdminUserPasswordByAdmin(request);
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
                    //if (result.Result != null)
                    //{
                    //    var userTokens = result.Result as List<UsersToken>;
                    //    if (userTokens != null)
                    //    {
                    //        foreach (var _token in userTokens)
                    //        {
                    //            await _tokenBlacklistService.AddToBlacklistAsync(_token.Token);
                    //        }
                    //    }
                    //}
                    result.Result = null;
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
        /// Block Unblock User
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("user/block-unblock")]
        public async Task<ActionResult> BlockUnblockUser([Required] int userId,[Required] string status)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.BlockUnblockUser(userId, status);
                if (result == null)
                {
                    ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                    return StatusCode(500, result);
                }
                else if (!result.IsSuccess)
                {
                    if (result.ResponseCode == 404)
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
                    //if (result.Result != null)
                    //{
                    //    var userTokens = result.Result as List<UsersToken>;
                    //    if (userTokens != null)
                    //    {
                    //        foreach (var _token in userTokens)
                    //        {
                    //            await _tokenBlacklistService.AddToBlacklistAsync(_token.Token);
                    //        }
                    //    }
                    //}
                    result.Result = null;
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
        /// Get all admin users
        /// </summary>
        /// <returns>AdminUsers list</returns>
        [HttpGet]
        [Route("users")]
        public async Task<ActionResult> GetAllUser()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("user", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                var result = await _userManagement.GetAllAdminUser();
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

        #region admin users profile

        /// <summary>
        /// Get specific user profile details
        /// </summary> 
        /// <returns></returns>
        [HttpGet]
        [Route("my-profile")]
        public async Task<ActionResult> GetUserByGuid()
        {
            try
            {
                var result = await _userManagement.GetAdminUserDetailsByGuid();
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
        /// Update user profile details
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("my-profile")]
        public async Task<ActionResult> UpdateProfile([FromForm] AdminUserProfileUpdateRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("my-profile", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }


                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.UpdateAdminUserProfile(request);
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
        /// Change password by user
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Updation status</returns>
        [HttpPut]
        [Route("change-password")]
        public async Task<ActionResult> ChangePassword([FromBody] AdminUserChangePasswordRequestDTO request)
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("change-password", accessType.Edit);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var result = await _userManagement.ChangeAdminUserPassword(request);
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
                    //if (result.Result != null)
                    //{
                    //    var userTokens = result.Result as List<UsersToken>;
                    //    if (userTokens != null)
                    //    {
                    //        foreach (var _token in userTokens)
                    //        {
                    //            await _tokenBlacklistService.AddToBlacklistAsync(_token.Token);
                    //        }
                    //    }
                    //}
                    result.Result = null;
                    //var accessToken = await HttpContext.GetTokenAsync("AdminScheme", "access_token");
                    //await _tokenBlacklistService.AddToBlacklistAsync(accessToken);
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

        #region get specific users

        /// <summary>
        /// Get all supervisors for dropdown
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("supervisors")]
        public async Task<ActionResult> GetAllSupervisors()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("assign-supervisor", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                var result = await _userManagement.GetAllSupervisor();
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
        /// Get all caretakers for dropdown
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("caretakers")]
        public async Task<ActionResult> GetAllCareTakers()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("assign-caretaker", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                var result = await _userManagement.GetAllCaretaker();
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
        /// Get all handymans for dropdown
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("handymans")]
        public async Task<ActionResult> GetAllHandymans()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("assign-handyman", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                var result = await _userManagement.GetAllHandyman();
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
        /// Get all handymans for dropdown
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("sales-staff")]
        public async Task<ActionResult> GetAllSalesStaffs()
        {
            try
            {
                bool _access = await _checkAccess.CheckAdminUserAccess("assign-sales-staff", accessType.View);
                if (!_access)
                {
                    ServerResult.ThrowForbidden();
                }

                var result = await _userManagement.GetAllSalesStaff();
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

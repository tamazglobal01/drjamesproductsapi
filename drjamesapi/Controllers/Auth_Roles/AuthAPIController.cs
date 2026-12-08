using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens; 
using System.Security.Claims;
using static drjamesapi.Helpers.ApiException;

namespace drjamesapi.Controllers.Auth_Roles
{
    /// <summary>
    /// This controller is used to create auth related methods
    /// </summary>
    [Route("api/v1/auth")]
    [ApiController]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "auth_roles")]
    public class AuthAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _conn;
        private readonly ILogger<AuthAPIController> _logger;
        private readonly IJwtAuthManager _jwtAuthManager;
        private readonly IActionContextAccessor _accessor;
        //private readonly ITokenBlacklistService _tokenBlacklistService;
        /// <summary>
        /// Controller constructor to inject services
        /// </summary>
        /// <param name="conn">AppDBContext database context service</param>
        /// <param name="logger">ILogger service</param>
        /// <param name="jwtAuthManager">JWTAuthManager service</param>
        /// <param name="accessor">IActionContextAccessor service</param>
        public AuthAPIController(ApplicationDbContext conn, ILogger<AuthAPIController> logger, IJwtAuthManager jwtAuthManager, IActionContextAccessor accessor)
        {
            _conn = conn;
            _logger = logger;
            _jwtAuthManager = jwtAuthManager;
            _accessor = accessor;
            //_tokenBlacklistService = tokenBlacklistService;
        }

        #region Admin user login 

        /// <summary>
        /// This method is used for admin user login
        /// </summary>
        /// <param name="request">AdminLoginRequestDTO object</param>
        /// <returns>Returns user token</returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("login")]
        public async Task<ActionResult> Login([FromBody] AdminLoginRequestDTO request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ServerResult.ThrowMissingJSON();
                }
                var loggedUser = await _jwtAuthManager.Login(_conn, request.userName, request.password);
                if (loggedUser == null)
                {
                    return Unauthorized("Incorrect username or password");
                } 

                if (loggedUser.Status == "Blocked")
                {
                    return Unauthorized("Incorrect username or password");
                }

                if (loggedUser.Status != "Active")
                {
                    return Unauthorized("Incorrect username or password");
                }

                string role = loggedUser.UserRole.ToString();
                if (role == string.Empty)
                {
                    return Unauthorized("Unauthorized user");
                }
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name,loggedUser.UserGuid),
                    new Claim("UserType", "SWRA"),
                    new Claim(ClaimTypes.Sid,CommonSettings.IPAddress(_accessor)),
                new Claim(ClaimTypes.Role, role)
                };
                var jwtResult = _jwtAuthManager.GenerateTokens(loggedUser.UserGuid, claims, _conn, "");
                _logger.LogInformation($"User [{request.userName}] logged in the system.");
                return Ok(new LoginResponseDTO
                {
                    UserName = request.userName,
                    Status = loggedUser.Status,
                    Role = role,
                    AccessToken = jwtResult.AccessToken,
                    RefreshToken = jwtResult.RefreshToken.TokenString
                });
            }
            catch (Exception ex)
            {
                ServerResult.ThrowServerError(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [Route("refresh-token")]
        public async Task<ActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var userName = User.Identity?.Name;
                _logger.LogInformation($"User [{userName}] is trying to refresh JWT token.");

                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    return Unauthorized();
                }

                var accessToken = await HttpContext.GetTokenAsync("AdminScheme", "access_token");

                var jwtResult = _jwtAuthManager.Refresh(request.RefreshToken, accessToken, _conn);
                _logger.LogInformation($"User [{userName}] has refreshed JWT token.");
                return Ok(new LoginResponseDTO
                {
                    UserName = userName,
                    Role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty,
                    AccessToken = jwtResult.AccessToken,
                    RefreshToken = jwtResult.RefreshToken.TokenString
                });
            }
            catch (SecurityTokenException e)
            {
                ServerResult.ThrowInvalidToken();
                return Unauthorized(e.Message); // return 401 so that the client side can redirect the user to login page
            }
        }

        /// <summary>
        /// This method is used to make the current user logout
        /// </summary>
        /// <returns>Returns logout status</returns>
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [Route("logout")]
        public async Task<ActionResult> Logout()
        {
            var userName = User.Identity?.Name;
            var accessToken = await HttpContext.GetTokenAsync("AdminScheme", "access_token");

            var LoggedList = await _conn.UsersToken.AsNoTracking().Where(x => x.Token == accessToken).ToListAsync();
            //remove token from token schema
            //foreach (var logged in LoggedList)
            //{
            //    if (logged.TokenValidTill > TimeStamps.UTCTime())
            //    {
            //        await _tokenBlacklistService.AddToBlacklistAsync(logged.Token);
            //    }
            //}
            _jwtAuthManager.RemoveRefreshTokenByUserName(userName, LoggedList);
            //remove token from db
            if (LoggedList.Count > 0)
            {
                _conn.UsersToken.RemoveRange(LoggedList);
                _conn.SaveChanges();
            }


            _logger.LogInformation($"User [{userName}] logged out the system.");
            return Ok(new ResponseDTO
            {
                IsSuccess = true,
                Message = "User logged out successfully",
                ResponseCode = 200
            });
        }
        #endregion


    }


}

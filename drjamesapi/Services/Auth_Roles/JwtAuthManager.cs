using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.Auth_Roles;
using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace drjamesapi.Services.Auth_Roles
{
    public class JwtAuthManager : IJwtAuthManager
    {
        public IImmutableDictionary<string, RefreshToken> UsersRefreshTokensReadOnlyDictionary => _usersRefreshTokens.ToImmutableDictionary();
        private readonly ConcurrentDictionary<string, RefreshToken> _usersRefreshTokens;  // can store in a database or a distributed cache
        private readonly DrJamesJwtTokenConfig _jwtTokenConfig;
        private readonly IActionContextAccessor _ipAddress;
        private readonly byte[] _secret;

        public JwtAuthManager(DrJamesJwtTokenConfig jwtTokenConfig, IActionContextAccessor ipAddress)
        {
            _jwtTokenConfig = jwtTokenConfig;
            _usersRefreshTokens = new ConcurrentDictionary<string, RefreshToken>();
            _secret = Encoding.ASCII.GetBytes(jwtTokenConfig.Secret);
            _ipAddress = ipAddress;
        }

        // optional: clean up expired refresh tokens
        public void RemoveExpiredRefreshTokens(DateTime now)
        {
            var expiredTokens = _usersRefreshTokens.Where(x => x.Value.ExpireAt < now).ToList();
            foreach (var expiredToken in expiredTokens)
            {
                _usersRefreshTokens.TryRemove(expiredToken.Key, out _);
            }
        }

        // can be more specific to ip, user agent, device name, etc.
        public int RemoveRefreshTokenByUserName(string userName, List<UsersToken> tokens)
        {
            int x = 0;
            var refreshTokens = _usersRefreshTokens.Where(x => x.Value.UserName == userName).ToList();
            foreach (var token in tokens)
            {
                _usersRefreshTokens.TryRemove(token.RefreshToken, out _);
            }
            return x;
        }

        public JwtAuthResult GenerateTokens(string uGuid, Claim[] claims, ApplicationDbContext _conn, string token)
        {
            var apiUsers = _conn.UsersToken.Where(x => x.Token == token).FirstOrDefault();
            DateTime timeNow = TimeStamps.UTCTime();
            DateTime tokenValidTill = timeNow.AddMinutes(_jwtTokenConfig.AccessTokenExpiration);
            var shouldAddAudienceClaim = string.IsNullOrWhiteSpace(claims?.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Aud)?.Value);
            var jwtToken = new JwtSecurityToken(
                _jwtTokenConfig.Issuer,
                shouldAddAudienceClaim ? _jwtTokenConfig.Audience : string.Empty,
                claims,
                expires: tokenValidTill,
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(_secret), SecurityAlgorithms.HmacSha256Signature));
            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            var refreshToken = new RefreshToken
            {
                UserName = uGuid,
                TokenString = GenerateRefreshTokenString(),
                ExpireAt = tokenValidTill.AddMinutes(_jwtTokenConfig.RefreshTokenExpiration)
            };


            if (apiUsers != null)
            {
                _conn.Entry(apiUsers).State = EntityState.Detached;
                UsersToken aPI = new UsersToken();
                aPI.Id = apiUsers.Id;
                _conn.Attach(aPI);
                aPI.Token = accessToken;
                aPI.RefreshToken = refreshToken.TokenString;
                aPI.RefreshTokenExpire = refreshToken.ExpireAt;
                aPI.TokenCreatedOn = timeNow;
                aPI.TokenValidTill = tokenValidTill;
                _conn.SaveChanges();
            }
            else
            {
                UsersToken aPI = new UsersToken();
                aPI.UserGuid = uGuid;
                aPI.Token = accessToken;
                aPI.RefreshToken = refreshToken.TokenString;
                aPI.RefreshTokenExpire = refreshToken.ExpireAt;
                aPI.TokenCreatedOn = timeNow;
                aPI.TokenValidTill = tokenValidTill;
                _conn.Add(aPI);
                _conn.SaveChanges();
            }
             

            return new JwtAuthResult
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public JwtAuthResult Refresh(string refreshToken, string accessToken, ApplicationDbContext _conn)
        {
            DateTime timeNow = TimeStamps.UTCTime();
            var (principal, jwtToken) = DecodeJwtToken(accessToken);
            if (jwtToken == null || !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256Signature))
            {
                throw new SecurityTokenException("Invalid token");
            }

            var userName = principal.Identity?.Name;
            if (!_usersRefreshTokens.TryGetValue(refreshToken, out var existingRefreshToken))
            {
                throw new SecurityTokenException("Invalid token");
            }
            if (existingRefreshToken.UserName != userName || existingRefreshToken.ExpireAt < timeNow)
            {
                throw new SecurityTokenException("Invalid token");
            }

            return GenerateTokens(userName, principal.Claims.ToArray(), _conn, accessToken); // need to recover the original claims
        }

        public (ClaimsPrincipal, JwtSecurityToken) DecodeJwtToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new SecurityTokenException("Invalid token");
            }
            var principal = new JwtSecurityTokenHandler()
                .ValidateToken(token,
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = _jwtTokenConfig.Issuer,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(_secret),
                        ValidAudience = _jwtTokenConfig.Audience,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    },
                    out var validatedToken);
            return (principal, validatedToken as JwtSecurityToken);
        }

        private static string GenerateRefreshTokenString()
        {
            var randomNumber = new byte[32];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<ResponseDTO> UserRegistrationAsync(ApplicationDbContext _conn, RegistrationRequestDTO requestDTO)
        {
            var result = new ResponseDTO();

            var _user = await _conn.AdminLogin.AnyAsync(x => x.UserId == requestDTO.UserId);
            if (_user)
            {
                result.IsSuccess = false;
                result.Message = "UserId already exist";
                return result;
            }

            AdminLogin reg = new AdminLogin();
            reg.UserId = requestDTO.UserId;
            //reg.UserRole = requestDTO.UserRole;
            reg.UserName = requestDTO.UserName;
            reg.EmailId = requestDTO.EmailId;
            reg.ContactNo = requestDTO.ContactNo;
            reg.UserGuid = Guid.NewGuid().ToString();
            reg.Status = "Active";
            reg.Password = CommonSettings.Encrypt(requestDTO.Password);
            reg.AddedBy = "System";
            reg.AddedOn = TimeStamps.UTCTime();
            reg.AddedIP = CommonSettings.IPAddress(_ipAddress);
            reg.log_time = TimeStamps.UTCTime();
            reg.log_ip = CommonSettings.IPAddress(_ipAddress);
            reg.RegisteredOn = TimeStamps.UTCTime();
            reg.reset_on = TimeStamps.UTCTime();
            reg.reset_id = "";
            await _conn.AdminLogin.AddAsync(reg);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "User registered successfully";
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                return result;
            }

        }

        /// <summary>
        /// Make login to admin
        /// </summary>
        /// <param name="dBCon">Database context</param>
        /// <param name="userName">Login user id</param>
        /// <param name="pWd">Password</param>
        /// <returns>Logged user details</returns>
        public async Task<AdminLogin> Login(ApplicationDbContext dBCon, string userName, string pWd)
        {
            var user = await dBCon.AdminLogin.Where(x => x.UserId == userName && x.Password == CommonSettings.Encrypt(pWd) && x.Status != "Deleted").FirstOrDefaultAsync();
            return user;
        }

        /// <summary>
        /// Get logged user details based on guid
        /// </summary>
        /// <param name="_conn">database context</param>
        /// <param name="userGuid">UserGuid</param>
        /// <returns>Logged user details</returns>
        public async Task<ResponseDTO> GetLoggedUserDetails(ApplicationDbContext _conn, string userGuid)
        {
            ResponseDTO responseDTO = new ResponseDTO();

            LoggedUserDetails loggedUser = new LoggedUserDetails();

            var user = await _conn.AdminLogin.AsNoTracking().FirstOrDefaultAsync(x => x.UserGuid == userGuid);
            if (user != null)
            {
              
                var role_ = await _conn.UserRoles.FirstOrDefaultAsync(x => x.Id == user.UserRole);

                loggedUser.Id = user.Id;
                loggedUser.ContactNo = user.ContactNo;
                loggedUser.EmailId = user.EmailId;
                loggedUser.LastLoggedOn = user.log_time == null ? user.log_time.Value : DateTime.Now;
                loggedUser.LoginId = user.UserId;
                loggedUser.RegisteredOn = user.AddedOn;
                loggedUser.RoleId = user.UserRole.ToString();
                loggedUser.RoleName = role_ == null ? "" : role_.RoleName;
                loggedUser.Status = user.Status;
                loggedUser.UserGuid = user.UserGuid;
                loggedUser.UserName = user.UserName;

                responseDTO.IsSuccess = true;
                responseDTO.Result = loggedUser;

            }
            else
            {
                responseDTO.IsSuccess = false;
                responseDTO.Message = "No User found";
            }
            return responseDTO;
        }
         

    }
}

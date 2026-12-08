
using drjamesapi.Data;
using drjamesapi.Models.Auth_Roles;
using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace drjamesapi.Services.IServices.Auth_Roles
{
    public interface IJwtAuthManager
    {
        IImmutableDictionary<string, RefreshToken> UsersRefreshTokensReadOnlyDictionary { get; }
        JwtAuthResult GenerateTokens(string username, Claim[] claims, ApplicationDbContext _conn, string token);
        JwtAuthResult Refresh(string refreshToken, string accessToken, ApplicationDbContext _conn);
        void RemoveExpiredRefreshTokens(DateTime now);
        int RemoveRefreshTokenByUserName(string userName, List<UsersToken> tokens);
        (ClaimsPrincipal, JwtSecurityToken) DecodeJwtToken(string token);
        Task<ResponseDTO> UserRegistrationAsync(ApplicationDbContext _conn, RegistrationRequestDTO requestDTO);
        Task<AdminLogin> Login(ApplicationDbContext dBCon, string userName, string pWd);
        Task<ResponseDTO> GetLoggedUserDetails(ApplicationDbContext _conn, string userGuid);
    }
}

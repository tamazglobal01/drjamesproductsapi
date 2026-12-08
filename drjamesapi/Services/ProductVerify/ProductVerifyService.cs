using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Model.DTO.ProductVerify;
using drjamesapi.Model.ProductVerify;
using drjamesapi.Models.DTO;
using drjamesapi.Services.IServices.Messagings;
using drjamesapi.Services.IServices.ProductVerify;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace drjamesapi.Services.ProductVerify
{
    /// <summary>
    /// Product code verification - ported from the old Dr James site (verifyProduct.aspx.cs for typed codes, p-verify.aspx.cs for QR links).
    /// </summary>
    public class ProductVerifyService : IProductVerifyService
    {
        private const string SiteName = "Dr James";
        private const int MaxCodeLength = 8;          // old page: txtcode.Text.Length <= 8
        private const int BlockAfterVerifications = 10; // old page: Count >= 10 blocks the code + mails admin

        private const string Success = "success";
        private const string Unverified = "unverified";
        private const string Blocked = "blocked";
        private const string Error = "error";

        private static readonly Regex UrlCodeRegex = new("^[A-Za-z0-9_-]{4,100}$", RegexOptions.Compiled);

        private readonly ApplicationDbContext _conn;
        private readonly IActionContextAccessor _ipAddress;
        private readonly IEMailService _emails;
        private readonly IGeoIpService _geo;
        private readonly ILogger<ProductVerifyService> _logger;
        private readonly IConfiguration _config;

        public ProductVerifyService(ApplicationDbContext conn, IActionContextAccessor ipAddress, IEMailService emails,
            IGeoIpService geo, ILogger<ProductVerifyService> logger, IConfiguration config)
        {
            _conn = conn;
            _ipAddress = ipAddress;
            _emails = emails;
            _geo = geo;
            _logger = logger;
            _config = config;
        }

        // ---------- POST (code typed in by the customer) ----------
        public async Task<ResponseDTO> VerifyProduct(ProductVerifyRequestDTO requestDTO)
        {
            var result = new ResponseDTO();
            var status = await Process((requestDTO.Code ?? "").Trim(), ClientIp());

            if (status == Error)
            {
                result.IsSuccess = false;
                result.ResponseCode = 500;
                result.Message = "There is some problem now. Please try after some time";
            }
            else if (status == Success)
            {
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "Product verified successfully";
            }
            else
            {
                result.IsSuccess = false;
                result.ResponseCode = 404;
                result.Message = status == Blocked ? "Code verified multiple times" : "Invalid code";
            }
            return result;
        }

        // ---------- QR URL path ----------
        public async Task<VerifyUrlResultDTO> VerifyByUrlCode(string urlCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(urlCode) || !UrlCodeRegex.IsMatch(urlCode))
                    return new VerifyUrlResultDTO { Status = Unverified };

                var map = await _conn.MainUrlMasters.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UrlCode == urlCode);

                if (map == null)
                    return new VerifyUrlResultDTO { Status = Unverified };

                var status = await Process(map.ProductCode.Trim(), ClientIp());
                return new VerifyUrlResultDTO { Status = status };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductVerifyService : VerifyByUrlCode failed");
                return new VerifyUrlResultDTO { Status = Error };
            }
        }

        /// <summary>
        /// Customer IP. The website calls this API from its server, so it sends the customer's address in
        /// X-Client-IP. The header is trusted only with the matching X-Website-Key, so it cannot be faked.
        /// </summary>
        private string ClientIp()
        {
            var headers = _ipAddress.ActionContext?.HttpContext.Request.Headers;
            var key = _config["Website:ApiKey"];

            if (headers != null && !string.IsNullOrEmpty(key)
                && CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(headers["X-Website-Key"].ToString()), Encoding.UTF8.GetBytes(key))
                && IPAddress.TryParse(headers["X-Client-IP"].ToString(), out var ip))
            {
                return ip.ToString();
            }

            return CommonSettings.IPAddress(_ipAddress);
        }

        // ---------- Shared core (same flow as btnverify_Click) ----------
        private async Task<string> Process(string code, string verifiedIp)
        {
            try
            {
                if (code.Length == 0 || code.Length > MaxCodeLength)
                    return Unverified;

                var upperCode = code.ToUpper();

                // select * from Prod_Code_Verify where Product_Code=@Code and (SiteName=@SiteName or SiteName is null)
                //   and ((Status != 'Deleted' and Status != 'Blocked') or Status is null)
                var master = await _conn.ProdCodeVerify.AsNoTracking().FirstOrDefaultAsync(x =>
                    x.ProductCode.ToUpper() == upperCode &&
                    (x.SiteName == SiteName || x.SiteName == null) &&
                    (x.Status == null || (x.Status != "Deleted" && x.Status != "Blocked")));

                if (master == null)
                {
                    // Blocked earlier (10+ verifications)? Let the website show the "multiple verification" message.
                    var wasBlocked = await _conn.ProdCodeVerify.AnyAsync(x =>
                        x.ProductCode.ToUpper() == upperCode &&
                        (x.SiteName == SiteName || x.SiteName == null) &&
                        x.Status == "Blocked");

                    return wasBlocked ? Blocked : Unverified;
                }

                var (country, city) = await _geo.LookupAsync(verifiedIp);
                var verifiedOn = TimeStamps.INTime(); // India time, as the old CommonClass.ISTINIDAtime()

                // ProductVerify.InsertCode
                _conn.DrJamesProductsVerification.Add(new DrJamesProductVerification
                {
                    SiteName = SiteName,
                    Code = master.ProductCode,
                    VerifiedIp = verifiedIp,
                    VerifiedOn = verifiedOn,
                    Country = country,
                    City = city,
                    Status = "Verified"
                });

                if (await _conn.SaveChangesAsync() <= 0)
                    return Error;

                // ProductVerify.CheckExist
                var count = await _conn.DrJamesProductsVerification
                    .CountAsync(x => x.Code.ToUpper() == upperCode);

                // This verification is still genuine (old page showed the success panel first),
                // the code is blocked for the NEXT attempt and the admin is mailed.
                if (count >= BlockAfterVerifications)
                {
                    // ProductVerify.BlockaCode
                    await _conn.ProdCodeVerify
                        .Where(x => x.ProductCode.ToUpper() == upperCode)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, "Blocked"));

                    try
                    {
                        await _emails.SendMailProductCodeLimitToAdmin(
                            master.ProductCode, SiteName, verifiedIp, city, country, verifiedOn);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("ProductVerifyService : alert mail failed " + ex.Message);
                    }
                }

                return Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductVerifyService : Process failed");
                return Error;
            }
        }
    }
}

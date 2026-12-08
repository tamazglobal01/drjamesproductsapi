using drjamesapi.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static drjamesapi.Helpers.ApiException;
using drjamesapi.Services.IServices.ProductVerify;
using drjamesapi.Model.DTO.ProductVerify;


namespace drjamesapi.Controllers.Website
{
    [Route("api/[controller]")]
    [ApiController]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "website")]
    public class VerifyProductController : ControllerBase
    {
        private readonly IProductVerifyService _verify;
        private readonly IConfiguration _config;

        /// <summary>
        /// Verify product constructor used to inject other services
        /// </summary>
        /// <param name="verify"></param>
        public VerifyProductController(IProductVerifyService verify, IConfiguration config)
        {
            _verify = verify;
            _config = config;
        }

        /// <summary>
        /// Verify a product code. 200 = genuine code, 404 = invalid / blocked code.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> VerifyProduct([FromBody] ProductVerifyRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                ServerResult.ThrowMissingJSON();
            }

            var result = await _verify.VerifyProduct(request);
            if (result == null)
            {
                ServerResult.ThrowServerError("There is some problem now. Please try after some time.");
                return StatusCode(500, result);
            }

            return StatusCode(result.ResponseCode, result);
        }
        /// <summary>
        /// Verify using the UrlCode in the QR link. Called only by the Next.js server.
        /// Returns 200 with { status: "success" | "unverified" | "blocked" | "error" }.
        /// </summary>
        // Controller
        [HttpGet("url/{urlCode}")]
        public async Task<ActionResult> VerifyByUrl(string urlCode)
        {
            var result = await _verify.VerifyByUrlCode(urlCode);
            return Ok(result);
        }

    }
}

using drjamesapi.Helpers;
using drjamesapi.Model.DTO;
using drjamesapi.Models.DTO;
using drjamesapi.Services.IServices.Messagings;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using static drjamesapi.Helpers.ApiException;

namespace drjamesapi.Controllers.Website
{
    [Route("api/[controller]")]
    [ApiController]
    [TypeFilter(typeof(CaptureExceptions))]
    [ApiExplorerSettings(GroupName = "website")]
    public class ContactUsController : ControllerBase
    {
        private readonly IEMailService _emails;
        private readonly IConfiguration _config;

        public ContactUsController(IEMailService emails, IConfiguration config)
        {
            _emails = emails;
            _config = config;
        }

        /// <summary>
        /// Send a contact request email to the admin. Called only by the website server,
        /// which does the reCAPTCHA check and sends Website:ApiKey in X-Website-Key.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ContactRequestDTO request)
        {
            var key = _config["Website:ApiKey"];
            if (string.IsNullOrEmpty(key) || !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(Request.Headers["X-Website-Key"].ToString()), Encoding.UTF8.GetBytes(key)))
            {
                return Unauthorized(new ResponseDTO
                {
                    IsSuccess = false,
                    ResponseCode = 401,
                    Message = "Not allowed."
                });
            }

            if (!ModelState.IsValid)
            {
                ServerResult.ThrowMissingJSON();
            }

            var status = await _emails.SendMailContactUsToAdmin(request);

            if (status != "Sent")
            {
                return StatusCode(500, new ResponseDTO
                {
                    IsSuccess = false,
                    ResponseCode = 500,
                    Message = "We could not send your message right now. Please try again later."
                });
            }

            return Ok(new ResponseDTO
            {
                IsSuccess = true,
                ResponseCode = 200,
                Message = "Thank you. We will get back to you soon."
            });
        }
    }
}
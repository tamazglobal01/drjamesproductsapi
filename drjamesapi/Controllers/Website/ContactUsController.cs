using drjamesapi.Helpers;
using drjamesapi.Model.DTO;
using drjamesapi.Models.DTO;
using drjamesapi.Services.IServices.Messagings;
using Microsoft.AspNetCore.Mvc;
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

        public ContactUsController(IEMailService emails)
        {
            _emails = emails;
        }

        /// <summary>
        /// Send a contact request email to the admin.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ContactRequestDTO request)
        {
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
using drjamesapi.Models.DTO;
using drjamesapi.Model.DTO.ProductVerify;

namespace drjamesapi.Services.IServices.ProductVerify

{
    public interface IProductVerifyService
    {
        Task<ResponseDTO> VerifyProduct(ProductVerifyRequestDTO requestDTO);

        /// <summary>
        /// Verify using the UrlCode from the QR link. clientIp is the real customer IP forwarded by the website.
        /// </summary>
        // Interface
        Task<VerifyUrlResultDTO> VerifyByUrlCode(string urlCode);
    }

}

using System.ComponentModel.DataAnnotations;

namespace drjamesapi.Model.DTO.ProductVerify
{
    public class ProductVerifyRequestDTO
    {
        /// <summary>
        /// Code printed on the product
        /// </summary>
        [Required]
        public string Code { get; set; } = string.Empty;
    }
}

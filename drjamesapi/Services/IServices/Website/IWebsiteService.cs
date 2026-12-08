using drjamesapi.Models.DTO;

namespace drjamesapi.Services.IServices.Website
{
    public interface IWebsiteService
    {
        /// <summary>
        /// Get all Clients
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllClients();

        /// <summary>
        /// Get all Testimonials
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllTestimonials();

        /// <summary>
        /// Get all Statistic Counts
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllStatisticCounts();

        /// <summary>
        /// Get all Gallery By Business verticle wise
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllGalleryByBusinessVerticles(string categoryName);

    }
}

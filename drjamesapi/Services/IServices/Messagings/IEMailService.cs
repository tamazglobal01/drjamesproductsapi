

using drjamesapi.Model.DTO;

namespace drjamesapi.Services.IServices.Messagings
{
    /// <summary>
    /// Service created for sending Emails
    /// </summary>
    public interface IEMailService
    {

        /// <summary>
        /// Send Mail for contact us to admin
        /// </summary>
        /// <param name="requestDTO">ContactUs details</param>
        /// <returns></returns>
        //Task<string> SendMailContactUsToAdmin(ContactRequestDTO requestDTO);
        //Task<string> SendMailCareersDetailsAdmin(CareersDTO requestDTO);    
        Task<string> SendMailProductCodeLimitToAdmin(string code, string siteName, string verifiedIp, string city, string country, DateTime verifiedOn);
        Task<string> SendMailContactUsToAdmin(ContactRequestDTO requestDTO);
    }
}

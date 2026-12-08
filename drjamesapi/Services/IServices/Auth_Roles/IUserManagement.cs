using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;

namespace drjamesapi.Services.IServices.Auth_Roles
{
    /// <summary>
    /// Interface to manage admin user account
    /// </summary>
    public interface IUserManagement
    {
        #region admin user management
        /// <summary>
        /// Add a new admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        Task<ResponseDTO> AddNewAdminUser(AdminUserRequestDTO requestDTO);
        /// <summary>
        /// Update a admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        Task<ResponseDTO> UpdateAdminUser(AdminUserUpdateRequestDTO requestDTO);
        /// <summary>
        /// Delete a admin user
        /// </summary>
        /// <param name="userId"></param> 
        /// <returns></returns>
        Task<ResponseDTO> DeleteAdminUser(int userId);
        /// <summary>
        /// Get all admin user
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllAdminUser();
        /// <summary>
        /// Get Admin user details by id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ResponseDTO> GetAdminUserDetails(int userId);
        /// <summary>
        /// Change admin user password by admin user
        /// </summary>
        /// <param name="requestDTO"></param> 
        /// <returns></returns>
        Task<ResponseDTO> CreateAdminUserPasswordByAdmin(AdminUserChangePasswordRequestByAdminDTO requestDTO);

        Task<ResponseDTO> BlockUnblockUser(int userId, string status);

        #endregion

        #region admin user profile management
        /// <summary>
        /// Get Admin user details
        /// </summary> 
        /// <returns></returns>
        Task<ResponseDTO> GetAdminUserDetailsByGuid();

        /// <summary>
        /// Change admin user password
        /// </summary>
        /// <param name="requestDTO"></param> 
        /// <returns></returns>
        Task<ResponseDTO> ChangeAdminUserPassword(AdminUserChangePasswordRequestDTO requestDTO);

        /// <summary>
        /// Update a admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        Task<ResponseDTO> UpdateAdminUserProfile(AdminUserProfileUpdateRequestDTO requestDTO);
        #endregion

        #region get specific users

        /// <summary>
        /// Get all supervisors for dropdown
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllSupervisor();
        /// <summary>
        /// Get all caretaker for dropdown
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllCaretaker();
        /// <summary>
        /// Get all handyman for dropdown
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllHandyman();
        /// <summary>
        /// Get all sales staff for dropdown
        /// </summary>
        /// <returns></returns>
        Task<ResponseDTO> GetAllSalesStaff();

        #endregion

    }
}

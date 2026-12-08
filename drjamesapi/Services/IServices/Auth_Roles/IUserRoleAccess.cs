using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;

namespace drjamesapi.Services.IServices.Auth_Roles
{
    /// <summary>
    /// This service is created to manage user role and access
    /// </summary>
    public interface IUserRoleAccess
    {
        #region PageGroup
        /// <summary>
        /// Page group creation
        /// </summary>
        /// <param name="pageGroup"></param>
        /// <returns>Creation Status</returns>
        Task<ResponseDTO> AddPageGroup(PageGroupRequestDTO pageGroup);

        /// <summary>
        /// Page group updation
        /// </summary>
        /// <param name="pageGroup"></param>
        /// <returns>Updation Status</returns>
        Task<ResponseDTO> UpdatePageGroup(PageGroupUpdateRequestDTO pageGroup);

        /// <summary>
        /// Page group deletion
        /// </summary>
        /// <param name="pageGroupId"></param>
        /// <returns>Deletion Status</returns>
        Task<ResponseDTO> DeletePageGroup(int pageGroupId);

        /// <summary>
        /// Page all PageGroup
        /// </summary> 
        /// <returns>PageGroup list</returns>
        Task<ResponseDTO> GetAllPageGroup();

        /// <summary>
        /// Get a specific PageGroup
        /// </summary> 
        /// <returns>PageGroup Detail</returns>
        Task<ResponseDTO> GetPageGroupDetails(int pageGroupId);
        #endregion

        #region PageMaster
        /// <summary>
        /// Page master creation
        /// </summary>
        /// <param name="pageMaster"></param>
        /// <returns>Creation Status</returns>
        Task<ResponseDTO> AddPageMaster(PageMasterRequestDTO pageMaster);

        /// <summary>
        /// Specific PageMaster updation
        /// </summary>
        /// <param name="pageMaster"></param>
        /// <returns>Updation Status</returns>
        Task<ResponseDTO> UpdatePageMaster(PageMasterUpdateRequestDTO pageMaster);

        /// <summary>
        /// Page master deletion
        /// </summary>
        /// <param name="pageMasterId"></param>
        /// <returns>Deletion Status</returns>
        Task<ResponseDTO> DeletePageMaster(int pageMasterId);

        /// <summary>
        /// Get all PageMaster
        /// </summary> 
        /// <returns>PageMaster list</returns>
        Task<ResponseDTO> GetAllPageMaster();

        /// <summary>
        /// get a specific page master
        /// </summary>
        /// <param name="pageMasterId"></param>
        /// <returns>PageMaster Detail</returns>
        Task<ResponseDTO> GetPageMasterDetails(int pageMasterId);
        #endregion

        #region UserRole
        /// <summary>
        /// UserRole creation
        /// </summary>
        /// <param name="userRole"></param>
        /// <returns>Creation Status</returns>
        Task<ResponseDTO> AddUserRole(UserRoleRequestDTO userRole);

        /// <summary>
        /// Specific UserRole updation
        /// </summary>
        /// <param name="userRole"></param>
        /// <returns>Updation Status</returns>
        Task<ResponseDTO> UpdateUserRole(UserRoleUpdateRequestDTO userRole);

        /// <summary>
        /// UserRole deletion
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>Deletion Status</returns>
        Task<ResponseDTO> DeleteUserRole(int roleId);

        /// <summary>
        /// Get all UserRole
        /// </summary> 
        /// <returns>UserRole list</returns>
        Task<ResponseDTO> GetAllUserRole();

        /// <summary>
        /// get a specific UserRole
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>UserRole Detail</returns>
        Task<ResponseDTO> GetUserRoleDetails(int roleId);
        #endregion

        #region RoleAccess

        /// <summary>
        /// User acccess creation
        /// </summary>
        /// <param name="userAccess"></param>
        /// <returns>Creation Status</returns>
        Task<ResponseDTO> AddRoleAccess(URARequestDTO userAccess);
        /// <summary>
        /// Specific page access updation
        /// </summary>
        /// <param name="userAccess"></param>
        /// <returns>Updation Status</returns>
        Task<ResponseDTO> AddOrUpdateUserRole(URARequestDTO userAccess);

        /// <summary>
        /// To check all access for specific page
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns></returns>
        Task<ResponseDTO> CheckPagelevelAccess(int pageId);

        /// <summary>
        /// To check all access for specific page
        /// </summary>
        /// <param name="pageUrl"></param>
        /// <returns></returns>
        Task<ResponseDTO> CheckPagelevelAccessByPageUrl(string pageUrl);
 
        /// <summary>
        /// Asynchronously retrieves page level acceess based on user role permissions.
        /// </summary>
        /// <param name="roleId">Role Id</param>
        /// <returns>page level acceess based on user role permissions</returns>
        Task<ResponseDTO> GetUserRolePageAccess(int roleId);

        /// <summary>
        /// Asynchronously retrieves menu links based on user role permissions.
        /// </summary>
        /// <returns>menu links based on user role permissions</returns>
        Task<ResponseDTO> RoleWiseMenuAccess();



        #endregion
    }
}

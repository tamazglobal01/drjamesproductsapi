using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.Auth_Roles;
using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices.Auth_Roles;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;

namespace drjamesapi.Services.Auth_Roles
{
    /// <summary>
    /// UserRoleAccess Service Implementation
    /// </summary>
    public class UserRoleAccess : IUserRoleAccess
    {
        private readonly ApplicationDbContext _conn;
        private readonly IActionContextAccessor _ipAddress;
        private readonly IHttpContextAccessor _httpConext;
        private readonly IMapper _mapper;
        private readonly string _connectionString;
        /// <summary>
        /// UserRoleAccess constructor used to inject other services
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="ipAddress"></param>
        /// <param name="mapper"></param>
        /// <param name="httpConext"></param>
        /// <param name="configuration"></param>
        public UserRoleAccess(ApplicationDbContext conn, IActionContextAccessor ipAddress, IMapper mapper, IHttpContextAccessor httpConext, IConfiguration configuration)
        {
            _conn = conn;
            _ipAddress = ipAddress;
            _mapper = mapper;
            _httpConext = httpConext;
            _connectionString = configuration.GetConnectionString("conAV");
        }

        #region PageGroup
        /// <summary>
        /// Page group creation
        /// </summary>
        /// <param name="pageGroup"></param>
        /// <returns>Creation Status</returns>
        public async Task<ResponseDTO> AddPageGroup(PageGroupRequestDTO pageGroup)
        {
            var result = new ResponseDTO();

            var _group = await _conn.PageGroup.AnyAsync(x => x.GroupName == pageGroup.GroupName);
            if (_group)
            {
                result.IsSuccess = false;
                result.Message = "PageGroup already exist";
                result.ResponseCode = 409;
                return result;
            }

            var addedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            addedBy = addedBy ?? "";

            PageGroup grp = new PageGroup();
            grp.GroupName = pageGroup.GroupName.Trim();
            grp.GroupOrder = pageGroup.GroupOrder;
            grp.GroupIcon = pageGroup.GroupIcon;
            grp.AddedBy = addedBy;
            grp.AddedOn = TimeStamps.UTCTime();
            grp.AddedIp = CommonSettings.IPAddress(_ipAddress);
            grp.Status = "Active";
            await _conn.PageGroup.AddAsync(grp);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "Page Group added successfully";
                result.ResponseCode = 201;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.ResponseCode = 500;
                result.Message = "There is some problem now. Please try after some time";
                return result;
            }
        }

        /// <summary>
        /// Page group updation
        /// </summary>
        /// <param name="pageGroup"></param>
        /// <returns>Updation Status</returns>
        public async Task<ResponseDTO> UpdatePageGroup(PageGroupUpdateRequestDTO pageGroup)
        {
            var result = new ResponseDTO();
            var _group = await _conn.PageGroup.FirstOrDefaultAsync(x => x.Id == pageGroup.Id && x.Status != "Deleted");
            if (_group == null)
            {
                result.IsSuccess = false;
                result.Message = "Page Group does not exist";
                result.ResponseCode = 409;
                return result;
            }

            var _groupE = await _conn.PageGroup.AnyAsync(x => x.GroupName == pageGroup.GroupName && x.Id != _group.Id);
            if (_groupE)
            {
                result.IsSuccess = false;
                result.ResponseCode = 409;
                result.Message = "Page Group already exist";
                return result;
            }


            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            _conn.Entry(_group).State = EntityState.Detached;
            PageGroup _grp = new PageGroup();
            _grp.Id = _group.Id;
            _conn.Attach(_grp);
            _grp.GroupName = pageGroup.GroupName.Trim();
            _grp.GroupOrder = pageGroup.GroupOrder;
            _grp.GroupIcon = pageGroup.GroupIcon;
            _grp.AddedBy = updatedBy;
            _grp.AddedOn = TimeStamps.UTCTime();
            _grp.AddedIp = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                PageGroupResponseDTO responseDTO = _mapper.Map<PageGroupResponseDTO>(_grp);
                result.Result = responseDTO;
                result.IsSuccess = true;
                result.Message = "Page Group updated successfully";
                result.ResponseCode = 200;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// Page group deletion
        /// </summary>
        /// <param name="pageGroupId"></param>
        /// <returns>Deletion Status</returns>
        public async Task<ResponseDTO> DeletePageGroup(int pageGroupId)
        {
            var result = new ResponseDTO();
            var _group = await _conn.PageGroup.FirstOrDefaultAsync(x => x.Id == pageGroupId && x.Status != "Deleted");
            if (_group == null)
            {
                result.IsSuccess = false;
                result.Message = "Group does not exist";
                result.ResponseCode = 404;
                return result;
            }

            var deletedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            deletedBy = deletedBy ?? "";

            _conn.Entry(_group).State = EntityState.Detached;
            PageGroup _grp = new PageGroup();
            _grp.Id = _group.Id;
            _conn.Attach(_grp);
            _grp.Status = "Deleted";
            _grp.AddedBy = deletedBy;
            _grp.AddedOn = TimeStamps.UTCTime();
            _grp.AddedIp = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "Group deleted successfully";
                result.ResponseCode = 200;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// Page all PageGroup
        /// </summary> 
        /// <returns>PageGroup list</returns>
        public async Task<ResponseDTO> GetAllPageGroup()
        {
            var rData = await _conn.PageGroup.Where(x => x.Status != "Deleted").ToListAsync();
            var response = new ResponseDTO();
            response.IsSuccess = true;
            response.Result = _mapper.Map<List<PageGroupResponseDTO>>(rData);
            response.ResponseCode = 200;
            return response;
        }

        /// <summary>
        /// Get a specific PageGroup
        /// </summary> 
        /// <returns>PageGroup Detail</returns>
        public async Task<ResponseDTO> GetPageGroupDetails(int pageGroupId)
        {
            var response = new ResponseDTO();
            var _loc = await _conn.PageGroup.Where(x => x.Id == pageGroupId && x.Status != "Deleted").FirstOrDefaultAsync();
            if (_loc == null)
            {
                response.IsSuccess = false;
                response.Message = "No group found";
                response.ResponseCode = 200;
                return response;
            }

            response.IsSuccess = true;
            response.Result = _mapper.Map<PageGroupResponseDTO>(_loc);
            response.ResponseCode = 200;
            return response;
        }
        #endregion

        #region PageMaster
        /// <summary>
        /// Page master creation
        /// </summary>
        /// <param name="pageMaster"></param>
        /// <returns>Creation Status</returns>
        public async Task<ResponseDTO> AddPageMaster(PageMasterRequestDTO pageMaster)
        {
            var result = new ResponseDTO();

            var addedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            addedBy = addedBy ?? "";

            PageMaster mstr = new PageMaster();
            mstr.PageGroup = pageMaster.PageGroup;
            mstr.PageName = pageMaster.PageName.Trim();
            mstr.PageLink = pageMaster.PageLink.Trim();
            mstr.PageDesc = pageMaster.PageDesc.Trim();
            mstr.ShowInMenu = pageMaster.ShowInMenu;
            mstr.PageOrder = pageMaster.PageOrder;
            mstr.AddedBy = addedBy;
            mstr.AddedOn = TimeStamps.UTCTime();
            mstr.AddedIp = CommonSettings.IPAddress(_ipAddress);
            mstr.Status = "Active";
            await _conn.PageMaster.AddAsync(mstr);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "Page added successfully";
                result.ResponseCode = 201;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// Specific PageMaster updation
        /// </summary>
        /// <param name="pageMaster"></param>
        /// <returns>Updation Status</returns>
        public async Task<ResponseDTO> UpdatePageMaster(PageMasterUpdateRequestDTO pageMaster)
        {
            var result = new ResponseDTO();
            var _page = await _conn.PageMaster.FirstOrDefaultAsync(x => x.Id == pageMaster.Id && x.Status != "Deleted");
            if (_page == null)
            {
                result.IsSuccess = false;
                result.Message = "Page Group does not exist";
                result.ResponseCode = 404;
                return result;
            }

            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            _conn.Entry(_page).State = EntityState.Detached;
            //PageMaster _pge = new PageMaster();
            //_pge.Id = _page.Id;
            //_conn.Attach(_pge);
            _page.PageName = pageMaster.PageName.Trim();
            _page.PageGroup = pageMaster.PageGroup;
            _page.PageLink = pageMaster.PageLink.Trim();
            _page.PageOrder = pageMaster.PageOrder;
            _page.ShowInMenu = pageMaster.ShowInMenu;
            _page.PageDesc = pageMaster.PageDesc.Trim();
            _page.AddedBy = updatedBy;
            _page.AddedOn = TimeStamps.UTCTime();
            _page.AddedIp = CommonSettings.IPAddress(_ipAddress);
            _conn.PageMaster.Update(_page);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                PageMasterResponseDTO responseDTO = _mapper.Map<PageMasterResponseDTO>(_page);
                result.Result = responseDTO;
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "Page updated successfully";
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.ResponseCode = 500;
                result.Message = "There is some problem now. Please try after some time";
                return result;
            }
        }

        /// <summary>
        /// Page master deletion
        /// </summary>
        /// <param name="pageMasterId"></param>
        /// <returns>Deletion Status</returns>
        public async Task<ResponseDTO> DeletePageMaster(int pageMasterId)
        {
            var result = new ResponseDTO();
            var _page = await _conn.PageMaster.FirstOrDefaultAsync(x => x.Id == pageMasterId && x.Status != "Deleted");
            if (_page == null)
            {
                result.IsSuccess = false;
                result.Message = "Page does not exist";
                result.ResponseCode = 404;
                return result;
            }

            var deletedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            deletedBy = deletedBy ?? "";

            _conn.Entry(_page).State = EntityState.Detached;
            PageMaster _pm = new PageMaster();
            _pm.Id = _page.Id;
            _conn.Attach(_pm);
            _pm.Status = "Deleted";
            _pm.AddedBy = deletedBy;
            _pm.AddedOn = TimeStamps.UTCTime();
            _pm.AddedIp = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "Page deleted successfully";
                result.ResponseCode = 200;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// Get all PageMaster
        /// </summary> 
        /// <returns>PageMaster list</returns>
        public async Task<ResponseDTO> GetAllPageMaster()
        {
            var _pageMaster = await _conn.PageMaster.Where(x => x.Status != "Deleted").Join(_conn.PageGroup.Where(x => x.Status != "Deleted"),
                                                _pageM => _pageM.PageGroup,
                                                grp => grp.Id,
                                                (_pageM, grp) => new PageMasterResponseDTO
                                                {
                                                    PageGroupName = grp.GroupName,
                                                    PageName = _pageM.PageName,
                                                    Id = _pageM.Id,
                                                    GroupIcon = grp.GroupIcon,
                                                    GroupOrder = grp.GroupOrder,
                                                    AddedOn = _pageM.AddedOn,
                                                    PageDesc = _pageM.PageDesc,
                                                    PageGroup = _pageM.PageGroup,
                                                    PageLink = _pageM.PageLink,
                                                    PageOrder = _pageM.PageOrder,
                                                    ShowInMenu = _pageM.ShowInMenu
                                                }).ToListAsync();


            //var _pageGroups = _mapper.Map<List<PageMasterResponseDTO>>(
            //    await _conn.PageGroup.Where(x => x.Status != "Deleted").OrderBy(x => x.GroupOrder).ToListAsync() //This is to get all the page group first
            //    );
            //foreach (var group in _pageGroups)
            //{
            //    group.Pages = _mapper.Map<List<PageMasterDetailsDTO>>(
            //        await _conn.PageMaster.Where(x => x.Status != "Deleted" && x.PageGroup == group.Id).OrderBy(x => x.PageOrder).ToListAsync() //Then load all the pages accordingly
            //        );
            //}


            var response = new ResponseDTO();
            response.IsSuccess = true;
            response.Result = _mapper.Map<List<PageMasterResponseDTO>>(_pageMaster);
            response.ResponseCode = 200;
            return response;
        }

        /// <summary>
        /// get a specific page master
        /// </summary>
        /// <param name="pageMasterId"></param>
        /// <returns>PageMaster Detail</returns>
        public async Task<ResponseDTO> GetPageMasterDetails(int pageMasterId)
        {
            var response = new ResponseDTO();
            var _loc = await _conn.PageMaster.Where(x => x.Id == pageMasterId && x.Status != "Deleted").FirstOrDefaultAsync();
            if (_loc == null)
            {
                response.IsSuccess = false;
                response.Message = "No page found";
                response.ResponseCode = 200;
                return response;
            }

            response.IsSuccess = true;
            response.Result = _mapper.Map<PageMasterResponseDTO>(_loc);
            response.ResponseCode = 200;
            return response;
        }
        #endregion

        #region UserRole
        /// <summary>
        /// UserRole creation
        /// </summary>
        /// <param name="userRole"></param>
        /// <returns>Creation Status</returns>
        public async Task<ResponseDTO> AddUserRole(UserRoleRequestDTO userRole)
        {
            var result = new ResponseDTO();

            var _role = await _conn.UserRoles.AnyAsync(x => x.RoleName == userRole.RoleName);
            if (_role)
            {
                result.IsSuccess = false;
                result.Message = "Role Name already exist";
                result.ResponseCode = 409;
                return result;
            }

            var addedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            addedBy = addedBy ?? "";

            UserRoles _ro = new UserRoles();
            _ro.RoleName = userRole.RoleName;
            _ro.AddedBy = addedBy;
            _ro.AddedOn = TimeStamps.UTCTime();
            _ro.AddedIP = CommonSettings.IPAddress(_ipAddress);
            _ro.Status = "Active";
            await _conn.UserRoles.AddAsync(_ro);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "Role added successfully";
                result.ResponseCode = 201;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// Specific UserRole updation
        /// </summary>
        /// <param name="userRole"></param>
        /// <returns>Updation Status</returns>
        public async Task<ResponseDTO> UpdateUserRole(UserRoleUpdateRequestDTO userRole)
        {
            var result = new ResponseDTO();
            var _role = await _conn.UserRoles.FirstOrDefaultAsync(x => x.Id == userRole.Id && x.Status != "Deleted");
            if (_role == null)
            {
                result.IsSuccess = false;
                result.Message = "Role does not exist";
                result.ResponseCode = 404;
                return result;
            }

            var _roleE = await _conn.UserRoles.AnyAsync(x => x.RoleName == userRole.RoleName && x.Id != _role.Id);
            if (_roleE)
            {
                result.IsSuccess = false;
                result.Message = "Role already exist";
                result.ResponseCode = 409;
                return result;
            }


            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            _conn.Entry(_role).State = EntityState.Detached;
            UserRoles _rle = new UserRoles();
            _rle.Id = _role.Id;
            _conn.Attach(_rle);
            _rle.RoleName = userRole.RoleName.Trim();
            _rle.AddedBy = updatedBy;
            _rle.AddedOn = TimeStamps.UTCTime();
            _rle.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                UserRoleResponseDTO cityResponseDTO = _mapper.Map<UserRoleResponseDTO>(_rle);
                result.Result = cityResponseDTO;
                result.IsSuccess = true;
                result.Message = "Role updated successfully";
                result.ResponseCode = 200;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// UserRole deletion
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>Deletion Status</returns>
        public async Task<ResponseDTO> DeleteUserRole(int roleId)
        {
            var result = new ResponseDTO();
            var _role = await _conn.UserRoles.FirstOrDefaultAsync(x => x.Id == roleId && x.Status != "Deleted");
            if (_role == null)
            {
                result.IsSuccess = false;
                result.Message = "Role does not exist";
                result.ResponseCode = 404;
                return result;
            }

            var deletedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            deletedBy = deletedBy ?? "";

            _conn.Entry(_role).State = EntityState.Detached;
            UserRoles _rle = new UserRoles();
            _rle.Id = _role.Id;
            _conn.Attach(_rle);
            _rle.Status = "Deleted";
            _rle.AddedBy = deletedBy;
            _rle.AddedOn = TimeStamps.UTCTime();
            _rle.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "Role deleted successfully";
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                return result;
            }
        }

        /// <summary>
        /// Get all UserRole
        /// </summary> 
        /// <returns>UserRole list</returns>
        public async Task<ResponseDTO> GetAllUserRole()
        {
            var rData = await _conn.UserRoles.Where(x => x.Status != "Deleted").ToListAsync();
            var response = new ResponseDTO();
            response.IsSuccess = true;
            response.Result = _mapper.Map<List<UserRoleResponseDTO>>(rData);
            response.ResponseCode = 200;
            return response;
        }

        /// <summary>
        /// get a specific UserRole
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>UserRole Detail</returns>
        public async Task<ResponseDTO> GetUserRoleDetails(int roleId)
        {
            var response = new ResponseDTO();
            var _loc = await _conn.UserRoles.Where(x => x.Id == roleId && x.Status != "Deleted").FirstOrDefaultAsync();
            if (_loc == null)
            {
                response.IsSuccess = false;
                response.Message = "No role found";
                response.ResponseCode = 200;
                return response;
            }

            response.IsSuccess = true;
            response.Result = _mapper.Map<UserRoleResponseDTO>(_loc);
            response.ResponseCode = 200;
            return response;
        }
        #endregion

        #region ManageRoleAccess

        /// <summary>
        /// User acccess creation
        /// </summary>
        /// <param name="userAccess"></param>
        /// <returns>Creation Status</returns>
        public async Task<ResponseDTO> AddRoleAccess(URARequestDTO userAccess)
        {
            var result = new ResponseDTO();

            var addedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            addedBy = addedBy ?? "";

            UserRolesAccess _ro = new UserRolesAccess();
            _ro.AddAccess = userAccess.AddAccess;
            _ro.EditAccess = userAccess.AddAccess;
            _ro.DeleteAccess = userAccess.DeleteAccess;
            _ro.ViewAccess = userAccess.ViewAccess;
            _ro.DownloadAccess = userAccess.DownloadAccess;
            _ro.RoleId = userAccess.RoleId;
            _ro.PageGroupId = userAccess.PageGroupId;
            _ro.PageId = userAccess.PageId;
            _ro.AddedBy = addedBy;
            _ro.AddedOn = TimeStamps.UTCTime();
            _ro.AddedIp = CommonSettings.IPAddress(_ipAddress);
            _ro.Status = "Active";
            await _conn.UserRolesAccess.AddAsync(_ro);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.Message = "Access added successfully";
                result.ResponseCode = 200;
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "There is some problem now. Please try after some time";
                result.ResponseCode = 500;
                return result;
            }
        }

        /// <summary>
        /// Specific page access updation
        /// </summary>
        /// <param name="userAccess"></param>
        /// <returns>Updation Status</returns>
        public async Task<ResponseDTO> AddOrUpdateUserRole(URARequestDTO userAccess)
        {
            var result = new ResponseDTO();
            var _roleA = await _conn.UserRolesAccess.AsNoTracking().FirstOrDefaultAsync(x => x.RoleId == userAccess.RoleId && x.PageGroupId == userAccess.PageGroupId && x.PageId == userAccess.PageId);
            if (_roleA == null)
            {
                var addedBy = _httpConext.HttpContext?.User?.Identity?.Name;
                addedBy = addedBy ?? "";

                UserRolesAccess _ro = new UserRolesAccess();
                _ro.AddAccess = userAccess.AddAccess;
                _ro.EditAccess = userAccess.EditAccess;
                _ro.DeleteAccess = userAccess.DeleteAccess;
                _ro.ViewAccess = userAccess.ViewAccess;
                _ro.DownloadAccess = userAccess.DownloadAccess;
                _ro.RoleId = userAccess.RoleId;
                _ro.PageGroupId = userAccess.PageGroupId;
                _ro.PageId = userAccess.PageId;
                _ro.AddedBy = addedBy;
                _ro.AddedOn = TimeStamps.UTCTime();
                _ro.AddedIp = CommonSettings.IPAddress(_ipAddress);
                _ro.Status = "Active";
                await _conn.UserRolesAccess.AddAsync(_ro);
                int _saved = await _conn.SaveChangesAsync();
                if (_saved > 0)
                {
                    result.IsSuccess = true;
                    result.Message = "Access added successfully";
                    result.ResponseCode = 200;
                    return result;
                }
                else
                {
                    result.IsSuccess = false;
                    result.Message = "There is some problem now. Please try after some time";
                    result.ResponseCode = 500;
                    return result;
                }
            }
            else
            {
                var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
                updatedBy = updatedBy ?? "";


                UserRolesAccess _rle = new UserRolesAccess();
                _rle.Id = _roleA.Id;
                _conn.Attach(_rle);
                _rle.AddAccess = userAccess.AddAccess;
                _rle.EditAccess = userAccess.EditAccess;
                _rle.DeleteAccess = userAccess.DeleteAccess;
                _rle.ViewAccess = userAccess.ViewAccess;
                _rle.DownloadAccess = userAccess.DownloadAccess;
                _rle.AddedBy = updatedBy;
                _rle.AddedOn = TimeStamps.UTCTime();
                _rle.AddedIp = CommonSettings.IPAddress(_ipAddress);

                _conn.Entry(_rle).Property(e => e.AddAccess).IsModified = true;
                _conn.Entry(_rle).Property(e => e.EditAccess).IsModified = true;
                _conn.Entry(_rle).Property(e => e.DeleteAccess).IsModified = true;
                _conn.Entry(_rle).Property(e => e.ViewAccess).IsModified = true;
                _conn.Entry(_rle).Property(e => e.DownloadAccess).IsModified = true;

                int _saved = await _conn.SaveChangesAsync();
                if (_saved > 0)
                {
                    result.IsSuccess = true;
                    result.Message = "Access updated successfully";
                    result.ResponseCode = 200;
                    return result;
                }
                else
                {
                    result.IsSuccess = false;
                    result.Message = "There is some problem now. Please try after some time";
                    result.ResponseCode = 500;
                    return result;
                }
            }
        }

        /// <summary>
        /// Checks and returns page-level access permissions for users.
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns>page-level access permissions for users</returns>
        public async Task<ResponseDTO> CheckPagelevelAccess(int pageId)
        {
            var response = new ResponseDTO();

            var role = _httpConext.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            int roleId = 0;
            int.TryParse(role, out roleId);

            var _access = await _conn.UserRolesAccess.Where(x => x.PageId == pageId && x.Status != "Deleted" && x.RoleId == roleId).FirstOrDefaultAsync();
            if (roleId == 1)
            {
                _access = new UserRolesAccess();
                _access.Status = "Active";
                _access.DeleteAccess = true;
                _access.ViewAccess = true;
                _access.DownloadAccess = true;
                _access.AddAccess = true;
                _access.EditAccess = true;
                _access.RoleId = 1;
                _access.PageId = pageId;
            }

            if (_access == null)
            {
                response.IsSuccess = false;
                response.Message = "No access found";
                response.ResponseCode = 200;
                return response;
            }

            response.IsSuccess = true;
            response.Result = _mapper.Map<URAResponseDTO>(_access);
            response.ResponseCode = 200;
            return response;
        }

        /// <summary>
        /// Asynchronously retrieves page level acceess based on user role permissions.
        /// </summary>
        /// <returns>page level acceess based on user role permissions</returns>
        public async Task<ResponseDTO> GetUserRolePageAccess(int roleId)
        {
            var response = new ResponseDTO();


            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RoleId", roleId);
                var users = await connection.QueryAsync<PageLevelAccessResponseDTO>(
                    "SELECT * FROM dbo.GetUserRoleAccess(@RoleId) ORDER BY GroupOrder, PageOrder",
                    parameters
                );
                response.IsSuccess = true;
                response.Result = users;
                response.ResponseCode = 200;
            }
            return response;

        }

        /// <summary>
        /// Asynchronously retrieves menu links based on user role permissions.
        /// </summary>
        /// <returns>menu links based on user role permissions</returns>
        public async Task<ResponseDTO> RoleWiseMenuAccess()
        {
            var response = new ResponseDTO();

            var role = _httpConext.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            int roleId = 0;
            int.TryParse(role, out roleId);

            //var param1 = new SqlParameter("RoleId", roleId);
            //var _access = await _conn.GetMenuLinks.FromSqlRaw($"execute dbo.GetMenuLinks @RoleId", param1).ToListAsync();

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RoleId", roleId);
                var menuLinks = await connection.QueryAsync<GetMenuLinksResponseDTO>(
                    "SELECT * FROM dbo.GetMenuLinks(@RoleId) ORDER BY GroupOrder, PageOrder",
                    parameters
                );
                response.IsSuccess = true;
                response.Result = menuLinks;
                response.ResponseCode = 200;
            }


            //response.IsSuccess = true;
            //response.Result = _mapper.Map<List<GetMenuLinksResponseDTO>>(_access);
            //response.ResponseCode = 200;
            return response;

        }

        /// <summary>
        /// Checks and returns page-level access permissions for users.
        /// </summary>
        /// <param name="pageUrl"></param>
        /// <returns>page-level access permissions for users</returns>
        public async Task<ResponseDTO> CheckPagelevelAccessByPageUrl(string pageUrl)
        {
            var response = new ResponseDTO();

            PageLevelAccessResponseDTO pageAccess = new PageLevelAccessResponseDTO();

            var role = _httpConext.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            int roleId = 0;
            int.TryParse(role, out roleId);
            if (roleId == 1)
            {
                pageAccess = new PageLevelAccessResponseDTO();
                pageAccess.DeleteAccess = true;
                pageAccess.ViewAccess = true;
                pageAccess.DownloadAccess = true;
                pageAccess.AddAccess = true;
                pageAccess.EditAccess = true;
                pageAccess.RoleId = 1;
                pageAccess.PageId = 0;
                pageAccess.PageLink = pageUrl;

                response.IsSuccess = true;
                response.Result = pageAccess;
                response.ResponseCode = 200;
                return response;
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RoleId", roleId);
                parameters.Add("@PageUrl", pageUrl);
                var users = await connection.QueryAsync<PageLevelAccessResponseDTO>(
                    "SELECT * FROM dbo.GetUserPageAccess(@RoleId, @PageUrl)",
                    parameters
                );

                pageAccess = _mapper.Map<PageLevelAccessResponseDTO>(users.FirstOrDefault());

                response.IsSuccess = true;
                response.Result = pageAccess;
                response.ResponseCode = 200;
            }
            return response;
        }

        #endregion
    }
}

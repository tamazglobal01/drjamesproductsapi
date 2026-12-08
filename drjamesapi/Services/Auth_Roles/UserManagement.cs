using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Models.Auth_Roles;
using drjamesapi.Models.DTO;
using drjamesapi.Models.DTO.Auth_Roles;
using drjamesapi.Services.IServices;
using drjamesapi.Services.IServices.Auth_Roles;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace drjamesapi.Services.Auth_Roles
{
    /// <summary>
    /// Class representing a UserManagement implementing IUserManagement interface
    /// </summary>
    public class UserManagement : IUserManagement
    {
        private readonly ApplicationDbContext _conn;
        private readonly IActionContextAccessor _ipAddress;
        private readonly IHttpContextAccessor _httpConext;
        private readonly IMapper _mapper;
        private readonly string _connectionString;
        

        /// <summary>
        /// UserManagement constructor used to inject other services
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="ipAddress"></param>
        /// <param name="mapper"></param>
        /// <param name="httpConext"></param>
        /// <param name="configuration"></param>
        /// <param name="s3Bucket"></param>
        /// <param name="blacklistService"></param>
        public UserManagement(ApplicationDbContext conn, IActionContextAccessor ipAddress, IMapper mapper, IHttpContextAccessor httpConext, IConfiguration configuration)
        {
            _conn = conn;
            _ipAddress = ipAddress;
            _mapper = mapper;
            _httpConext = httpConext;
            _connectionString = configuration.GetConnectionString("conAV") ?? "";
           
        }


        #region admin user management
        /// <summary>
        /// Add a new admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> AddNewAdminUser(AdminUserRequestDTO requestDTO)
        {
            var result = new ResponseDTO();

            var _user = await _conn.AdminLogin.AnyAsync(x => x.UserId == requestDTO.UserId && x.Status !="Deleted");
            if (_user)
            {
                result.IsSuccess = false;
                result.Message = "Login Id already exist";
                result.ResponseCode = 409;
                return result;
            }

            var addedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            addedBy = addedBy ?? "";

            string fileName = "";
            if (requestDTO.ProfileImage != null)
            {
                var ext = Path.GetExtension(requestDTO.ProfileImage.FileName);
                string random = Guid.NewGuid().ToString();
                fileName = "admusers/" + random + "_" + Path.GetFileNameWithoutExtension(requestDTO.ProfileImage.FileName).Replace(" ", "-").Replace(".", "") + ext;
                //fileName = await _s3Bucket.UploadFileToS3(requestDTO.ProfileImage, fileName);
            }


            AdminLogin reg = new AdminLogin();
            reg.UserId = requestDTO.UserId;
            reg.UserRole = requestDTO.UserRole;
            reg.UserName = requestDTO.UserName;
            reg.EmailId = requestDTO.EmailId;
            reg.ContactNo = requestDTO.ContactNo;
            reg.UserGuid = Guid.NewGuid().ToString();
            reg.Status = "Active";
            reg.Password = CommonSettings.Encrypt(requestDTO.Password);
            reg.AddedBy = addedBy;
            reg.ProfileImage = fileName;
            reg.AddedOn = TimeStamps.UTCTime();
            reg.AddedIP = CommonSettings.IPAddress(_ipAddress);
            reg.log_time = TimeStamps.UTCTime();
            reg.log_ip = CommonSettings.IPAddress(_ipAddress);
            reg.RegisteredOn = TimeStamps.UTCTime();
            reg.reset_on = TimeStamps.UTCTime();
            reg.reset_id = "";
            reg.DOJ = requestDTO.DOJ;
            await _conn.AdminLogin.AddAsync(reg);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.Message = "User added successfully";
                result.IsSuccess = true;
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
        /// Update a admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> UpdateAdminUser(AdminUserUpdateRequestDTO requestDTO)
        {
            var result = new ResponseDTO();

            var _user = await _conn.AdminLogin.FindAsync(requestDTO.Id);
            if (_user == null)
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_user.Status == "Deleted")
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }

            string fileName = "";
            if (requestDTO.ProfileImage != null)
            {
                //var deleteOldFile = _s3Bucket.DeleteFileFromS3(_user.ProfileImage);

                var ext = Path.GetExtension(requestDTO.ProfileImage.FileName);
                string random = Guid.NewGuid().ToString();
                fileName = "admusers/" + random + "_" + Path.GetFileNameWithoutExtension(requestDTO.ProfileImage.FileName).Replace(" ", "-").Replace(".", "") + ext;
                //fileName = await _s3Bucket.UploadFileToS3(requestDTO.ProfileImage, fileName);
            }
            else
            {
                fileName = _user.ProfileImage;
            }

            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            _conn.Entry(_user).State = EntityState.Detached;
            AdminLogin _cUser = new AdminLogin();
            _cUser.Id = _user.Id;
            _conn.Attach(_cUser);
            _cUser.UserRole = requestDTO.UserRole;
            _cUser.UserId = requestDTO.UserId;
            _cUser.UserName = requestDTO.UserName;
            _cUser.EmailId = requestDTO.EmailId;
            _cUser.ContactNo = requestDTO.ContactNo;
            _cUser.AddedBy = updatedBy;
            _cUser.DOJ = requestDTO.DOJ;
            _cUser.ProfileImage = fileName;
            _cUser.AddedOn = TimeStamps.UTCTime();
            _cUser.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "User updated successfully";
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
        /// Delete a admin user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> DeleteAdminUser(int userId)
        {
            var result = new ResponseDTO();
            var _pUser = await _conn.AdminLogin.FindAsync(userId);
            if (_pUser == null)
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_pUser.Status == "Deleted")
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }

            if (_pUser.ProfileImage != null)
            {
                //delete file from bucket
                //var deleteOldFile = _s3Bucket.DeleteFileFromS3(_pUser.ProfileImage);
            }


            var deletedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            deletedBy = deletedBy ?? "";

            _conn.Entry(_pUser).State = EntityState.Detached;
            AdminLogin _user = new AdminLogin();
            _user.Id = _pUser.Id;
            _conn.Attach(_user);
            _user.Status = "Deleted";
            _user.AddedBy = deletedBy;
            _user.AddedOn = TimeStamps.UTCTime();
            _user.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                var userTokens = await _conn.UsersToken.Where(x => x.UserGuid == _pUser.UserGuid).ToListAsync();

                result.IsSuccess = true;
                result.Result = userTokens;
                result.ResponseCode = 200;
                result.Message = "User deleted successfully";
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
        /// Get all admin user
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDTO> GetAllAdminUser()
        {
            var response = new ResponseDTO();
            response.IsSuccess = true;
            var rData = await _conn.AdminLogin.Where(x => x.Status != "Deleted").OrderByDescending(x => x.Id).ToListAsync();
            List<AdminUserResponseDTO> poResponseDTO = _mapper.Map<List<AdminUserResponseDTO>>(rData);
            foreach (var item in poResponseDTO)
            {
                var _role = await _conn.UserRoles.FirstOrDefaultAsync(x => x.Id == item.UserRole);
                item.RoleName = _role?.RoleName ?? "";
            }
            response.Result = poResponseDTO;
            response.ResponseCode = 200;
            return response;
        }
        /// <summary>
        /// Get Admin user details by id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> GetAdminUserDetails(int userId)
        {
            var response = new ResponseDTO();

            var _pUser = await _conn.AdminLogin.FindAsync(userId);
            if (_pUser == null)
            {
                response.IsSuccess = false;
                response.Message = "User does not exist";
                response.ResponseCode = 404;
                return response;
            }
            if (_pUser.Status == "Deleted")
            {
                response.IsSuccess = false;
                response.Message = "User does not exist";
                response.ResponseCode = 404;
                return response;
            }

            AdminUserResponseDTO poResponseDTO = _mapper.Map<AdminUserResponseDTO>(_pUser);
            response.IsSuccess = true;
            response.Result = poResponseDTO;
            response.ResponseCode = 200;
            return response;
        }
        /// <summary>
        /// Change admin user password by admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> CreateAdminUserPasswordByAdmin(AdminUserChangePasswordRequestByAdminDTO requestDTO)
        {
            var result = new ResponseDTO();
            var _pUser = await _conn.AdminLogin.FindAsync(requestDTO.Id);
            if (_pUser == null)
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_pUser.Status == "Deleted")
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }


            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            _conn.Entry(_pUser).State = EntityState.Detached;
            AdminLogin _user = new AdminLogin();
            _user.Id = _pUser.Id;
            _conn.Attach(_user);
            _user.Password = CommonSettings.Encrypt(requestDTO.NewPassword); ;
            _user.AddedBy = updatedBy;
            _user.AddedOn = TimeStamps.UTCTime();
            _user.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                var userTokens = await _conn.UsersToken.Where(x => x.UserGuid == _pUser.UserGuid).ToListAsync();
                //foreach (var _token in userTokens)
                //{
                //    await _blacklistService.AddToBlacklistAsync(_token.Token);
                //}




                result.Result = userTokens;
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "Password changed successfully";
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

        public async Task<ResponseDTO> BlockUnblockUser(int userId, string status)
        {
            var result = new ResponseDTO();
            var _pUser = await _conn.AdminLogin.FindAsync(userId);
            if (_pUser == null)
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_pUser.Status == "Deleted")
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }

            if (status != "Blocked" && status != "Unblock")
            {
                result.IsSuccess = false;
                result.Message = "Invalid status";
                result.ResponseCode = 404;
                return result;
            }

            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            _pUser.Status = status == "Blocked" ? "Blocked" : "Active";
            _pUser.AddedBy = updatedBy;
            _pUser.AddedOn = TimeStamps.UTCTime();
            _pUser.AddedIP = CommonSettings.IPAddress(_ipAddress);
            _conn.AdminLogin.Update(_pUser);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                var userTokens = await _conn.UsersToken.Where(x => x.UserGuid == _pUser.UserGuid).ToListAsync();
                result.Result = userTokens;
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "User " + status + " successfully";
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

        //
        #endregion

        #region admin user profile management

        /// <summary>
        /// Get Admin user details by UserGuid
        /// </summary> 
        /// <returns></returns>
        public async Task<ResponseDTO> GetAdminUserDetailsByGuid()
        {
            var response = new ResponseDTO();

            var userGuid = _httpConext.HttpContext?.User?.Identity?.Name;
            userGuid = userGuid ?? "";

            var _pUser = await _conn.AdminLogin.FirstOrDefaultAsync(x => x.UserGuid == userGuid);
            if (_pUser == null)
            {
                response.IsSuccess = false;
                response.Message = "User does not exist";
                response.ResponseCode = 404;
                return response;
            }
            if (_pUser.Status == "Deleted")
            {
                response.IsSuccess = false;
                response.Message = "User does not exist";
                response.ResponseCode = 404;
                return response;
            }



            AdminUserResponseDTO poResponseDTO = _mapper.Map<AdminUserResponseDTO>(_pUser);

            var _role = await _conn.UserRoles.FirstOrDefaultAsync(x => x.Id == poResponseDTO.UserRole);
            poResponseDTO.RoleName = _role?.RoleName ?? "";
            response.IsSuccess = true;
            response.Result = poResponseDTO;
            response.ResponseCode = 200;
            return response;
        }
        /// <summary>
        /// Change admin user password
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> ChangeAdminUserPassword(AdminUserChangePasswordRequestDTO requestDTO)
        {
            var result = new ResponseDTO();

            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            var _pUser = await _conn.AdminLogin.AsNoTracking().FirstOrDefaultAsync(x => x.UserGuid == updatedBy);
            if (_pUser == null)
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_pUser.Status == "Deleted")
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_pUser.Password != CommonSettings.Encrypt(requestDTO.CurrentPassword))
            {
                result.IsSuccess = false;
                result.Message = "Current password does not exist";
                result.ResponseCode = 500;
                return result;
            }



            _conn.Entry(_pUser).State = EntityState.Detached;
            AdminLogin _user = new AdminLogin();
            _user.Id = _pUser.Id;
            _conn.Attach(_user);
            _user.Password = CommonSettings.Encrypt(requestDTO.NewPassword); ;
            _user.AddedBy = updatedBy;
            _user.AddedOn = TimeStamps.UTCTime();
            _user.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                var userTokens = await _conn.UsersToken.Where(x => x.UserGuid == updatedBy).ToListAsync();
                //foreach (var _token in userTokens)
                //{
                //    await _blacklistService.AddToBlacklistAsync(_token.Token);
                //}
                result.Result = userTokens;
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "Password changed successfully";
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
        /// Update a admin user
        /// </summary>
        /// <param name="requestDTO"></param>
        /// <returns></returns>
        public async Task<ResponseDTO> UpdateAdminUserProfile(AdminUserProfileUpdateRequestDTO requestDTO)
        {
            var result = new ResponseDTO();
            var updatedBy = _httpConext.HttpContext?.User?.Identity?.Name;
            updatedBy = updatedBy ?? "";

            var _user = await _conn.AdminLogin.AsNoTracking().FirstOrDefaultAsync(x => x.UserGuid == updatedBy);
            if (_user == null)
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }
            if (_user.Status == "Deleted")
            {
                result.IsSuccess = false;
                result.Message = "User does not exist";
                result.ResponseCode = 404;
                return result;
            }

            string fileName = "";
            if (requestDTO.ProfileImage != null)
            {
                //var deleteOldFile = _s3Bucket.DeleteFileFromS3(_user.ProfileImage);

                var ext = Path.GetExtension(requestDTO.ProfileImage.FileName);
                string random = Guid.NewGuid().ToString();
                fileName = "admusers/" + random + "_" + Path.GetFileNameWithoutExtension(requestDTO.ProfileImage.FileName).Replace(" ", "-").Replace(".", "") + ext;
                //fileName = await _s3Bucket.UploadFileToS3(requestDTO.ProfileImage, fileName);
            }
            else
            {
                fileName = _user.ProfileImage;
            }

            _conn.Entry(_user).State = EntityState.Detached;
            AdminLogin _cUser = new AdminLogin();
            _cUser.Id = _user.Id;
            _conn.Attach(_cUser);
            _cUser.UserRole = requestDTO.UserRole;
            _cUser.UserName = requestDTO.UserName;
            _cUser.EmailId = requestDTO.EmailId;
            _cUser.ContactNo = requestDTO.ContactNo;
            _cUser.AddedBy = updatedBy;
            _cUser.ProfileImage = fileName;
            _cUser.DOJ = requestDTO.DOJ;
            _cUser.AddedOn = TimeStamps.UTCTime();
            _cUser.AddedIP = CommonSettings.IPAddress(_ipAddress);
            int _saved = await _conn.SaveChangesAsync();
            if (_saved > 0)
            {
                result.IsSuccess = true;
                result.ResponseCode = 200;
                result.Message = "Profile updated successfully";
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
        #endregion

        #region specific users

        /// <summary>
        /// Get all supervisors for dropdown
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDTO> GetAllSupervisor()
        {
            var response = new ResponseDTO();

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                //parameters.Add("@Id", propertyGuid);
                var _flats = await connection.QueryAsync<SpecificUserResponseDTO>(
                    @"SELECT a.UserGuid, a.UserName, r.RoleName, r.Id AS RoleId FROM AdminLogin a INNER JOIN UserRoles r ON r.Id = a.UserRole WHERE a.Status = 'Active' AND r.Status = 'Active' AND LOWER(REPLACE(r.RoleName, ' ', '')) = 'supervisor' ORDER BY a.UserName"
                );
                response.IsSuccess = true;
                response.Result = _flats;
                response.ResponseCode = 200;
            }
            return response;
        }
        /// <summary>
        /// Get all caretaker for dropdown
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDTO> GetAllCaretaker()
        {
            var response = new ResponseDTO();

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                //parameters.Add("@Id", propertyGuid);
                var _flats = await connection.QueryAsync<SpecificUserResponseDTO>(
                    @"SELECT a.UserGuid, a.UserName, r.RoleName, r.Id AS RoleId FROM AdminLogin a INNER JOIN UserRoles r ON r.Id = a.UserRole WHERE a.Status = 'Active' AND r.Status = 'Active' AND LOWER(REPLACE(r.RoleName, ' ', '')) = 'caretaker' ORDER BY a.UserName"
                );
                response.IsSuccess = true;
                response.Result = _flats;
                response.ResponseCode = 200;
            }
            return response;
        }
        /// <summary>
        /// Get all handyman for dropdown
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDTO> GetAllHandyman()
        {
            var response = new ResponseDTO();

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                //parameters.Add("@Id", propertyGuid);
                var _flats = await connection.QueryAsync<SpecificUserResponseDTO>(
                    @"SELECT a.UserGuid, a.UserName, r.RoleName, r.Id AS RoleId FROM AdminLogin a INNER JOIN UserRoles r ON r.Id = a.UserRole WHERE a.Status = 'Active' AND r.Status = 'Active' AND LOWER(REPLACE(r.RoleName, ' ', '')) = 'handyman' ORDER BY a.UserName"
                );
                response.IsSuccess = true;
                response.Result = _flats;
                response.ResponseCode = 200;
            }
            return response;
        }
        /// <summary>
        /// Get all sales staff for dropdown
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDTO> GetAllSalesStaff()
        {
            var response = new ResponseDTO();

            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                //parameters.Add("@Id", propertyGuid);
                var _flats = await connection.QueryAsync<SpecificUserResponseDTO>(
                    @"SELECT a.UserGuid, a.UserName, r.RoleName, r.Id AS RoleId FROM AdminLogin a INNER JOIN UserRoles r ON r.Id = a.UserRole WHERE a.Status = 'Active' AND r.Status = 'Active' AND LOWER(REPLACE(r.RoleName, ' ', '')) = 'salesstaff' ORDER BY a.UserName"
                );
                response.IsSuccess = true;
                response.Result = _flats;
                response.ResponseCode = 200;
            }
            return response;
        }

        #endregion


    }
}

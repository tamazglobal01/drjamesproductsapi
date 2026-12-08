using static drjamesapi.Helpers.StaticVariables;

namespace drjamesapi.Services.IServices.Auth_Roles
{
    public interface ICheckUserAccess
    {
        Task<bool> CheckAdminUserAccess(string pageLink, accessType acType);
    }
}

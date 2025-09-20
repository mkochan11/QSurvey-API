using ApplicationCore.Requests.User;
using ApplicationCore.WebModels;

namespace ApplicationCore.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserRolesWebModel> AddUserToRole(AddUserToRoleRequest request);
        Task<UserRolesWebModel> GetUserRoles(string userId);
    }
}

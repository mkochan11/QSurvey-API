using ApplicationCore.Exceptions;
using ApplicationCore.Requests.User;
using ApplicationCore.Services.Interfaces;
using ApplicationCore.WebModels;
using DataModel.Entities;
using Microsoft.AspNetCore.Identity;

namespace ApplicationCore.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<UserRolesWebModel> AddUserToRole(AddUserToRoleRequest request)
        {
            var user = default(AppUser);

            if (request.UserId != null)
            {
                user = await _userManager.FindByIdAsync(request.UserId) ?? throw new NotFoundException($"User with Id {request.UserId} not found.");
            }
            else if(request.Email != null)
            {
                user = await _userManager.FindByEmailAsync(request.Email) ?? throw new NotFoundException($"User with Email {request.Email} not found.");
            }
            else
            {
                throw new BadRequestException("Either UserId or Email must be provided in the request.");
            }    
            
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in request.Roles)
            {
                if (!roles.Contains(role))
                {
                    var roleExists = await _roleManager.RoleExistsAsync(role);

                    if (roleExists)
                    {
                        var result = await _userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            return new UserRolesWebModel
            {
                Id = user.Id,
                Roles = [.. userRoles]
            };
        }

        public async Task<UserRolesWebModel> GetUserRoles(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId) ?? throw new NotFoundException($"User with Id {userId} not found.");

            var userRoles = await _userManager.GetRolesAsync(user);

            return new UserRolesWebModel
            {
                Id = user.Id,
                Roles = [.. userRoles]
            };
        }
    }
}

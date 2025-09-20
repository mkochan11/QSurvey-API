using ApplicationCore.Constants;
using DataModel.Entities;
using Infrastructure.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppIdentityDbContextSeed
    {
        public static async Task<SeedUsersIds> SeedAsync(AppIdentityDbContext appIdentityDbContext, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!await userManager.Users.AnyAsync())
            {
                await EnsureRolesExist(roleManager);

                var seedUsersIds = new SeedUsersIds();

                if (appIdentityDbContext.Database.IsNpgsql())
                {
                    appIdentityDbContext.Database.Migrate();
                }

                var adminUser = new AppUser
                {
                    Email = "admin@qSurvey.com",
                    UserName = "admin@qSurvey.com"
                };
                var adminResult = await userManager.CreateAsync(adminUser, AuthorizationConstants.DEFAULT_ADMIN_PASSWORD);
                if (adminResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Administrator");
                    seedUsersIds.AdminId = (await userManager.FindByEmailAsync(adminUser.Email))?.Id;
                }
                else
                {
                    throw new Exception($"Failed to create Admin user: {string.Join(", ", adminResult.Errors.Select(e => e.Description))}");
                }

                var creator = new AppUser
                {
                    Email = "creator@qSurvey.com",
                    UserName = "creator@qSurvey.com"
                };
                var creatorResult = await userManager.CreateAsync(creator, AuthorizationConstants.DEFAULT_CREATOR_PASSWORD);
                if (creatorResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(creator, "Creator");
                    seedUsersIds.CreatorId = (await userManager.FindByEmailAsync(creator.Email))?.Id;
                }
                else
                {
                    throw new Exception($"Failed to create Creator user: {string.Join(", ", creatorResult.Errors.Select(e => e.Description))}");
                }

                var responder = new AppUser
                {
                    Email = "responder@qSurvey.com",
                    UserName = "responder@qSurvey.com"
                };
                var responderResult = await userManager.CreateAsync(responder, AuthorizationConstants.DEFAULT_RESPONDER_PASSWORD);
                if (responderResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(responder, "Responder");
                    seedUsersIds.ResponderId = (await userManager.FindByEmailAsync(responder.Email))?.Id;
                }
                else
                {
                    throw new Exception($"Failed to create Responder user: {string.Join(", ", responderResult.Errors.Select(e => e.Description))}");
                }

                return seedUsersIds;
            }
            else
            {
                return new SeedUsersIds();
            }
        }

        private static async Task EnsureRolesExist(RoleManager<IdentityRole> roleManager)
        {
            var roles = new[] { "Administrator", "Creator", "Responder"};

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}


using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Academix.Data.RoleSeeding
{
    public static class AdminSeeder
    {
        public static async Task SeedAdminAsync(
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            string adminEmail = configuration["AdminCredentials:Email"]
                ?? throw new InvalidOperationException("Admin email is not configured.");

            string adminPassword = configuration["AdminCredentials:Password"]
                ?? throw new InvalidOperationException("Admin password is not configured.");

            IdentityUser? admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                IdentityResult result = await userManager.CreateAsync(admin, adminPassword);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Administrator"))
            {
                IdentityResult roleResult = await userManager.AddToRoleAsync(admin, "Administrator");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}

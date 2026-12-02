using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Data.RoleSeeding
{
    public static class AdminSeeder
    {
        public static async Task SeedAdminAsync(UserManager<IdentityUser> userManager)
        {
            const string adminEmail = "admin@academix.com";
            const string adminPassword = "admin123";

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
                    throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}

using Microsoft.AspNetCore.Identity;

namespace Academix.Data.RoleSeeding
{
    public class IdentitySeeder
    {
        private static readonly string[] Roles = new[] { "Administrator", "User" };

        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (string role in Roles)
            {
                bool roleExists = await roleManager.RoleExistsAsync(role);

                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}

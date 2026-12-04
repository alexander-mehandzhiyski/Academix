using Academix.Data;
using Academix.Data.RoleSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using static Academix.Web.Extensions.ServiceCollectionExtension;

namespace Academix.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                ConfigureAccountOptions(builder.Configuration, options);
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddControllersWithViews();
            builder.Services.AddApplicationServices();

            WebApplication app = builder.Build();

            using (IServiceScope scope = app.Services.CreateScope())
            {
                RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                UserManager<IdentityUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                await IdentitySeeder.SeedRolesAsync(roleManager);
                await AdminSeeder.SeedAdminAsync(userManager);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }

        private static void ConfigureAccountOptions(ConfigurationManager configuration, IdentityOptions options)
        {
            /* SignIn options */
            options.SignIn.RequireConfirmedAccount = configuration
                .GetValue<bool>("AccountOptions:SignIn:RequireConfirmedAccount");

            /* Password options */
            options.Password.RequireDigit = configuration
                .GetValue<bool>("AccountOptions:Password:RequireDigit"); 
            options.Password.RequireLowercase = configuration
                .GetValue<bool>("AccountOptions:Password:RequireLowercase"); 
            options.Password.RequireUppercase = configuration
                .GetValue<bool>("AccountOptions:Password:RequireUppercase"); 
            options.Password.RequiredUniqueChars = configuration
                .GetValue<int>("AccountOptions:Password:RequiredUniqueChars"); 
            options.Password.RequiredLength = configuration
                .GetValue<int>("AccountOptions:Password:RequiredLength"); 
            options.Password.RequireNonAlphanumeric = configuration
                .GetValue<bool>("AccountOptions:Password:RequireNonAlphanumeric");

            /* User options */
            options.User.RequireUniqueEmail = configuration
                .GetValue<bool>("AccountOptions:User:RequireUniqueEmail");
        }
    }
}

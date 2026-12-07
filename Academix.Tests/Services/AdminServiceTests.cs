
using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Academix.Tests
{
    public class AdminServiceTests
    {
        private static ApplicationDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static UserManager<IdentityUser> CreateUserManager(
            ApplicationDbContext context)
        {
            var store = new UserStore<IdentityUser>(context);

            return new UserManager<IdentityUser>(
                store,
                Options.Create(new IdentityOptions()),
                new PasswordHasher<IdentityUser>(),
                new IUserValidator<IdentityUser>[]
                {
                    new UserValidator<IdentityUser>()
                },
                new IPasswordValidator<IdentityUser>[]
                {
                    new PasswordValidator<IdentityUser>()
                },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                Mock.Of<ILogger<UserManager<IdentityUser>>>());
        }

        private static RoleManager<IdentityRole> CreateRoleManager(
            ApplicationDbContext context)
        {
            var store = new RoleStore<IdentityRole>(context);

            return new RoleManager<IdentityRole>(
                store,
                new IRoleValidator<IdentityRole>[]
                {
                    new RoleValidator<IdentityRole>()
                },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                Mock.Of<ILogger<RoleManager<IdentityRole>>>());
        }

        private static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            await roleManager.CreateAsync(new IdentityRole("Administrator"));
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        private static async Task<IdentityUser> CreateUserAsync(
            UserManager<IdentityUser> userManager,
            string email,
            string role)
        {
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user);

            Assert.True(result.Succeeded);

            var roleResult = await userManager.AddToRoleAsync(user, role);

            Assert.True(roleResult.Succeeded);

            return user;
        }

        [Fact]
        public async Task ChangeUserRoleAsync_WithInvalidRole_ShouldReturnFalse()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                "user1", "SuperAdmin", "admin1");

            Assert.False(result);
        }

        [Fact]
        public async Task ChangeUserRoleAsync_WithNonExistingUser_ShouldReturnFalse()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                "missing", "Administrator", "admin1");

            Assert.False(result);
        }

        [Fact]
        public async Task ChangeUserRoleAsync_AdminDemotingSelf_ShouldReturnFalse()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            var admin = await CreateUserAsync(
                userManager, "admin@test.com", "Administrator");

            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                admin.Id, "User", admin.Id);

            Assert.False(result);

            Assert.True(
                await userManager.IsInRoleAsync(admin, "Administrator"));
        }

        [Fact]
        public async Task ChangeUserRoleAsync_WithExistingRole_ShouldReturnTrue()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            var user = await CreateUserAsync(
                userManager, "user@test.com", "User");

            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                user.Id, "User", "admin1");

            Assert.True(result);
            Assert.True(await userManager.IsInRoleAsync(user, "User"));
        }

        [Fact]
        public async Task ChangeUserRoleAsync_LastAdministrator_ShouldReturnFalse()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            var admin = await CreateUserAsync(
                userManager, "admin@test.com", "Administrator");

            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                admin.Id, "User", "anotherAdmin");

            Assert.False(result);

            Assert.True(
                await userManager.IsInRoleAsync(admin, "Administrator"));
        }

        [Fact]
        public async Task ChangeUserRoleAsync_WithMultipleAdministrators_ShouldDemoteUser()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            var admin1 = await CreateUserAsync(
                userManager, "admin1@test.com", "Administrator");

            await CreateUserAsync(
                userManager, "admin2@test.com", "Administrator");

            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                admin1.Id, "User", "anotherAdmin");

            Assert.True(result);
            Assert.False(
                await userManager.IsInRoleAsync(admin1, "Administrator"));
            Assert.True(
                await userManager.IsInRoleAsync(admin1, "User"));
        }

        [Fact]
        public async Task ChangeUserRoleAsync_UserToAdministrator_ShouldPromoteUser()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            var user = await CreateUserAsync(
                userManager, "user@test.com", "User");

            var service = new AdminService(context, userManager);

            var result = await service.ChangeUserRoleAsync(
                user.Id, "Administrator", "admin1");

            Assert.True(result);
            Assert.True(
                await userManager.IsInRoleAsync(user, "Administrator"));
            Assert.False(
                await userManager.IsInRoleAsync(user, "User"));
        }

        [Fact]
        public async Task GetAllUsersAsync_ShouldReturnAllUsers()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            await CreateUserAsync(userManager, "user1@test.com", "User");
            await CreateUserAsync(userManager, "user2@test.com", "User");
            await CreateUserAsync(userManager, "admin@test.com", "Administrator");

            var service = new AdminService(context, userManager);

            var result = await service.GetAllUsersAsync(null, 1, 10);

            Assert.Equal(3, result.Users.Count());
            Assert.Equal(1, result.CurrentPage);
            Assert.Equal(1, result.TotalPages);
        }

        [Fact]
        public async Task GetAllUsersAsync_WithSearchTerm_ShouldFilterUsers()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            await CreateUserAsync(userManager, "alex@test.com", "User");
            await CreateUserAsync(userManager, "maria@test.com", "User");

            var service = new AdminService(context, userManager);

            var result = await service.GetAllUsersAsync("alex", 1, 10);

            Assert.Single(result.Users);
            Assert.Equal("alex@test.com", result.Users.First().Email);
            Assert.Equal("alex", result.SearchTerm);
        }

        [Fact]
        public async Task GetAllUsersAsync_WithPagination_ShouldReturnCorrectPage()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            await CreateUserAsync(userManager, "a@test.com", "User");
            await CreateUserAsync(userManager, "b@test.com", "User");
            await CreateUserAsync(userManager, "c@test.com", "User");

            var service = new AdminService(context, userManager);

            var result = await service.GetAllUsersAsync(null, 2, 2);

            Assert.Single(result.Users);
            Assert.Equal(2, result.CurrentPage);
            Assert.Equal(2, result.TotalPages);
            Assert.Equal("c@test.com", result.Users.First().Email);
        }

        [Fact]
        public async Task GetAllUsersAsync_WithNoMatchingUsers_ShouldReturnEmptyCollection()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var service = new AdminService(context, userManager);

            var result = await service.GetAllUsersAsync("missing", 1, 10);

            Assert.Empty(result.Users);
            Assert.Equal(0, result.TotalPages);
        }

        [Fact]
        public async Task GetDashboardDataAsync_ShouldReturnCorrectCounts()
        {
            using var context = CreateDbContext();

            var userManager = CreateUserManager(context);
            var roleManager = CreateRoleManager(context);

            await SeedRolesAsync(roleManager);

            await CreateUserAsync(userManager, "user1@test.com", "User");
            await CreateUserAsync(userManager, "user2@test.com", "User");

            context.Subjects.AddRange(
                new Subject { Id = 1, Name = "Math", Description = "Math" },
                new Subject { Id = 2, Name = "Physics", Description = "Physics" });

            context.StudyTasks.Add(new StudyTask
            {
                Id = 1,
                Title = "Task",
                Description = "Description",
                DueDate = DateTime.Today.AddDays(2),
                SubjectId = 1,
                UserId = "user1"
            });

            context.Exams.Add(new Exam
            {
                Id = 1,
                Title = "Exam",
                Grade = 5.50m,
                ExamDate = DateTime.Now.AddDays(5),
                SubjectId = 1,
                UserId = "user1"
            });

            context.StudyNotes.Add(new StudyNote
            {
                Id = 1,
                Title = "Note",
                Content = "Content",
                SubjectId = 1,
                UserId = "user1",
                CreatedOn = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var service = new AdminService(context, userManager);

            var result = await service.GetDashboardDataAsync();

            Assert.Equal(2, result.TotalUsers);
            Assert.Equal(2, result.TotalSubjects);
            Assert.Equal(1, result.TotalStudyTasks);
            Assert.Equal(1, result.TotalExams);
            Assert.Equal(1, result.TotalStudyNotes);
        }
    }
}

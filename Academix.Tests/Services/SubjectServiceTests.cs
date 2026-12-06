using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core;
using Academix.Web.ViewModels.Subject;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Academix.Tests.Services
{
    public class SubjectServiceTests
    {
        private static ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetCatalogSubjectsAsync_ShouldReturnAllSubjects()
        {
            using ApplicationDbContext context = CreateDbContext();

            context.Subjects.AddRange(
                new Subject { Name = "Mathematics" },
                new Subject { Name = "Programming" });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            IEnumerable<SubjectViewModel> result =
                await service.GetCatalogSubjectsAsync(null);

            Assert.Equal(2, result.Count());
            Assert.Equal("Mathematics", result.First().Name);
        }

        [Fact]
        public async Task GetMySubjectsAsync_ShouldReturnOnlyUserSubjects()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject mathematics = new Subject { Name = "Mathematics" };
            Subject programming = new Subject { Name = "Programming" };

            context.Subjects.AddRange(mathematics, programming);
            await context.SaveChangesAsync();

            context.UsersSubjects.AddRange(
                new UserSubject
                {
                    UserId = "user1",
                    SubjectId = mathematics.Id
                },
                new UserSubject
                {
                    UserId = "user2",
                    SubjectId = programming.Id
                });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            IEnumerable<SubjectViewModel> result =
                await service.GetMySubjectsAsync("user1");

            Assert.Single(result);
            Assert.Equal("Mathematics", result.First().Name);
            Assert.True(result.First().IsAdded);
        }

        [Fact]
        public async Task AddSubjectToMySubjectsAsync_ShouldAddSubject()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            bool result =
                await service.AddSubjectToMySubjectsAsync(subject.Id, "user1");

            Assert.True(result);

            Assert.True(await context.UsersSubjects.AnyAsync(
                us => us.SubjectId == subject.Id && us.UserId == "user1"));
        }

        [Fact]
        public async Task AddSubjectToMySubjectsAsync_ShouldReturnFalse_WhenSubjectDoesNotExist()
        {
            using ApplicationDbContext context = CreateDbContext();

            SubjectService service = new SubjectService(context);

            bool result =
                await service.AddSubjectToMySubjectsAsync(999, "user1");

            Assert.False(result);
        }

        [Fact]
        public async Task AddSubjectToMySubjectsAsync_ShouldReturnFalse_WhenAlreadyAdded()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            context.UsersSubjects.Add(new UserSubject
            {
                UserId = "user1",
                SubjectId = subject.Id
            });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            bool result =
                await service.AddSubjectToMySubjectsAsync(subject.Id, "user1");

            Assert.False(result);
        }

        [Fact]
        public async Task RemoveSubjectFromMySubjectsAsync_ShouldRemoveSubject()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            context.UsersSubjects.Add(new UserSubject
            {
                UserId = "user1",
                SubjectId = subject.Id
            });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            bool result =
                await service.RemoveSubjectFromMySubjectsAsync(subject.Id, "user1");

            Assert.True(result);
            Assert.Empty(context.UsersSubjects);
        }

        [Fact]
        public async Task RemoveSubjectFromMySubjectsAsync_ShouldReturnFalse_WhenNotAdded()
        {
            using ApplicationDbContext context = CreateDbContext();

            SubjectService service = new SubjectService(context);

            bool result =
                await service.RemoveSubjectFromMySubjectsAsync(999, "user1");

            Assert.False(result);
        }

        [Fact]
        public async Task CreateSubjectAsync_ShouldCreateSubject()
        {
            using ApplicationDbContext context = CreateDbContext();

            SubjectService service = new SubjectService(context);

            SubjectInputModel model = new SubjectInputModel
            {
                Name = "  Mathematics  ",
                Description = "  Algebra and Geometry  "
            };

            bool result = await service.CreateSubjectAsync(model);

            Assert.True(result);

            Subject created = await context.Subjects.SingleAsync();

            Assert.Equal("Mathematics", created.Name);
            Assert.Equal("Algebra and Geometry", created.Description);
        }

        [Fact]
        public async Task CreateSubjectAsync_ShouldReturnFalse_WhenNameAlreadyExists()
        {
            using ApplicationDbContext context = CreateDbContext();

            context.Subjects.Add(new Subject { Name = "Mathematics" });
            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            SubjectInputModel model = new SubjectInputModel
            {
                Name = " mathematics "
            };

            bool result = await service.CreateSubjectAsync(model);

            Assert.False(result);
            Assert.Single(context.Subjects);
        }

        [Fact]
        public async Task EditSubjectAsync_ShouldUpdateSubject()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Math" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            SubjectInputModel model = new SubjectInputModel
            {
                Name = "Mathematics",
                Description = "Algebra and Geometry"
            };

            bool result = await service.EditSubjectAsync(subject.Id, model);

            Assert.True(result);

            Subject updated = await context.Subjects.FindAsync(subject.Id)
                ?? throw new InvalidOperationException();

            Assert.Equal("Mathematics", updated.Name);
            Assert.Equal("Algebra and Geometry", updated.Description);
        }

        [Fact]
        public async Task EditSubjectAsync_ShouldReturnFalse_WhenSubjectDoesNotExist()
        {
            using ApplicationDbContext context = CreateDbContext();

            SubjectService service = new SubjectService(context);

            SubjectInputModel model = new SubjectInputModel
            {
                Name = "Mathematics"
            };

            bool result = await service.EditSubjectAsync(999, model);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSubjectAsync_ShouldDeleteSubject_WhenNoDependenciesExist()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            bool result = await service.DeleteSubjectAsync(subject.Id);

            Assert.True(result);
            Assert.Empty(context.Subjects);
        }

        [Fact]
        public async Task DeleteSubjectAsync_ShouldReturnFalse_WhenSubjectDoesNotExist()
        {
            using ApplicationDbContext context = CreateDbContext();

            SubjectService service = new SubjectService(context);

            bool result = await service.DeleteSubjectAsync(999);

            Assert.False(result);
        }

        [Fact]
        public async Task GetSubjectByIdAsync_ShouldReturnSubject_WhenUserHasAddedIt()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            context.UsersSubjects.Add(new UserSubject
            {
                UserId = "user1",
                SubjectId = subject.Id
            });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            SubjectViewModel? result =
                await service.GetSubjectByIdAsync(subject.Id, "user1");

            Assert.NotNull(result);
            Assert.Equal("Mathematics", result.Name);
            Assert.True(result.IsAdded);
        }

        [Fact]
        public async Task GetSubjectByIdAsync_ShouldReturnNull_WhenSubjectDoesNotBelongToUser()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            SubjectViewModel? result =
                await service.GetSubjectByIdAsync(subject.Id, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllSubjectsForAdminAsync_ShouldReturnAllSubjects()
        {
            using ApplicationDbContext context = CreateDbContext();

            context.Subjects.AddRange(
                new Subject { Name = "Mathematics" },
                new Subject { Name = "Programming" });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            IEnumerable<SubjectViewModel> result =
                await service.GetAllSubjectsForAdminAsync();

            Assert.Equal(2, result.Count());
            Assert.All(result, subject => Assert.False(subject.IsAdded));
        }

        [Fact]
        public async Task EditSubjectAsync_ShouldReturnFalse_WhenNameAlreadyExists()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject first = new Subject { Name = "Mathematics" };
            Subject second = new Subject { Name = "Programming" };

            context.Subjects.AddRange(first, second);
            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            SubjectInputModel model = new SubjectInputModel
            {
                Name = "Mathematics"
            };

            bool result = await service.EditSubjectAsync(second.Id, model);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSubjectAsync_ShouldReturnFalse_WhenSubjectHasUserDependencies()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            context.UsersSubjects.Add(new UserSubject
            {
                UserId = "user1",
                SubjectId = subject.Id
            });

            await context.SaveChangesAsync();

            SubjectService service = new SubjectService(context);

            bool result = await service.DeleteSubjectAsync(subject.Id);

            Assert.False(result);
            Assert.NotNull(await context.Subjects.FindAsync(subject.Id));
        }
    }
}


using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core;
using Academix.Web.ViewModels.StudyTask;
using Microsoft.EntityFrameworkCore;

namespace Academix.Tests.Services
{
    public class StudyTaskServiceTests
    {
        private static ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

            return new ApplicationDbContext(options);
        }

        private static async Task<Subject> AddSubjectForUserAsync(
            ApplicationDbContext context, string userId)
        {
            Subject subject = new Subject
            {
                Name = "Mathematics"
            };

            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            context.UsersSubjects.Add(new UserSubject
            {
                UserId = userId,
                SubjectId = subject.Id
            });

            await context.SaveChangesAsync();

            return subject;
        }

        private static StudyTaskInputModel CreateInputModel(
            int subjectId, DateTime? dueDate = null)
        {
            return new StudyTaskInputModel
            {
                Title = "Prepare for exam",
                Description = "Study algebra",
                SubjectId = subjectId,
                DueDate = dueDate ?? DateTime.Today.AddDays(5)
            };
        }

        [Fact]
        public async Task CreateStudyTaskAsync_ShouldCreateTask_WhenUserHasAccess()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTaskService service = new StudyTaskService(context);

            StudyTaskInputModel model = CreateInputModel(subject.Id);

            bool result = await service.CreateStudyTaskAsync(model, "user1");

            Assert.True(result);

            StudyTask created = await context.StudyTasks.SingleAsync();

            Assert.Equal("Prepare for exam", created.Title);
            Assert.Equal("user1", created.UserId);
            Assert.Equal(subject.Id, created.SubjectId);
            Assert.False(created.IsCompleted);
        }

        [Fact]
        public async Task CreateStudyTaskAsync_ShouldReturnFalse_WhenUserHasNoAccess()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.CreateStudyTaskAsync(
                CreateInputModel(subject.Id), "user1");

            Assert.False(result);
            Assert.Empty(context.StudyTasks);
        }

        [Fact]
        public async Task CreateStudyTaskAsync_ShouldReturnFalse_WhenDueDateIsInPast()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.CreateStudyTaskAsync(
                CreateInputModel(subject.Id, DateTime.Today.AddDays(-1)),
                "user1");

            Assert.False(result);
            Assert.Empty(context.StudyTasks);
        }

        [Fact]
        public async Task DeleteStudyTaskAsync_ShouldDeleteTask_WhenUserOwnsTask()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Prepare for exam",
                Description = "Study algebra",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.DeleteStudyTaskAsync(task.Id, "user1");

            Assert.True(result);
            Assert.Empty(context.StudyTasks);
        }

        [Fact]
        public async Task DeleteStudyTaskAsync_ShouldReturnFalse_WhenTaskBelongsToAnotherUser()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Prepare for exam",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.DeleteStudyTaskAsync(task.Id, "user2");

            Assert.False(result);
            Assert.Single(context.StudyTasks);
        }

        [Fact]
        public async Task EditStudyTaskAsync_ShouldUpdateTask()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Old title",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            StudyTaskInputModel model = new StudyTaskInputModel
            {
                Title = "New title",
                Description = "Updated description",
                SubjectId = subject.Id,
                DueDate = DateTime.Today.AddDays(10)
            };

            bool result = await service.EditStudyTaskAsync(
                task.Id, model, "user1");

            Assert.True(result);

            StudyTask updated = await context.StudyTasks.FindAsync(task.Id)
                ?? throw new InvalidOperationException();

            Assert.Equal("New title", updated.Title);
            Assert.Equal("Updated description", updated.Description);
        }

        [Fact]
        public async Task EditStudyTaskAsync_ShouldReturnFalse_WhenDueDateIsInPast()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Old title",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            StudyTaskInputModel model = CreateInputModel(
                subject.Id, DateTime.Today.AddDays(-1));

            bool result = await service.EditStudyTaskAsync(
                task.Id, model, "user1");

            Assert.False(result);
            Assert.Equal("Old title",
                (await context.StudyTasks.FindAsync(task.Id))!.Title);
        }

        [Fact]
        public async Task GetStudyTaskByIdAsync_ShouldReturnTask_WhenUserHasAccess()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Prepare for exam",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            StudyTaskViewModel? result =
                await service.GetStudyTaskByIdAsync(task.Id, "user1");

            Assert.NotNull(result);
            Assert.Equal("Prepare for exam", result.Title);
            Assert.Equal("Mathematics", result.SubjectName);
        }

        [Fact]
        public async Task GetStudyTaskByIdAsync_ShouldReturnNull_WhenUserDoesNotOwnTask()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Prepare for exam",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            StudyTaskViewModel? result =
                await service.GetStudyTaskByIdAsync(task.Id, "user2");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudyTasksBySubjectAsync_ShouldReturnOnlyUserTasks()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            context.StudyTasks.AddRange(
                new StudyTask
                {
                    Title = "Task 1",
                    DueDate = DateTime.Today.AddDays(5),
                    SubjectId = subject.Id,
                    UserId = "user1"
                },
                new StudyTask
                {
                    Title = "Task 2",
                    DueDate = DateTime.Today.AddDays(10),
                    SubjectId = subject.Id,
                    UserId = "user2"
                });

            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            IEnumerable<StudyTaskViewModel> result =
                await service.GetStudyTasksBySubjectAsync(subject.Id, "user1");

            Assert.Single(result);
            Assert.Equal("Task 1", result.First().Title);
        }

        [Fact]
        public async Task GetStudyTasksBySubjectAsync_ShouldReturnEmpty_WhenUserHasNoAccess()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            IEnumerable<StudyTaskViewModel> result =
                await service.GetStudyTasksBySubjectAsync(subject.Id, "user1");

            Assert.Empty(result);
        }

        [Fact]
        public async Task SetStudyTaskCompletedAsync_ShouldUpdateCompletionStatus()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Prepare for exam",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1",
                IsCompleted = false
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.SetStudyTaskCompletedAsync(
                task.Id, true, "user1");

            Assert.True(result);
            Assert.True((await context.StudyTasks.FindAsync(task.Id))!.IsCompleted);
        }

        [Fact]
        public async Task SetStudyTaskCompletedAsync_ShouldReturnFalse_WhenTaskDoesNotBelongToUser()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTask task = new StudyTask
            {
                Title = "Prepare for exam",
                DueDate = DateTime.Today.AddDays(5),
                SubjectId = subject.Id,
                UserId = "user1"
            };

            context.StudyTasks.Add(task);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.SetStudyTaskCompletedAsync(
                task.Id, true, "user2");

            Assert.False(result);
        }

        [Fact]
        public async Task UserHasAccessToSubjectAsync_ShouldReturnTrue_WhenUserHasAccess()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = await AddSubjectForUserAsync(context, "user1");

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.UserHasAccessToSubjectAsync(
                subject.Id, "user1");

            Assert.True(result);
        }

        [Fact]
        public async Task UserHasAccessToSubjectAsync_ShouldReturnFalse_WhenUserHasNoAccess()
        {
            using ApplicationDbContext context = CreateDbContext();

            Subject subject = new Subject { Name = "Mathematics" };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            StudyTaskService service = new StudyTaskService(context);

            bool result = await service.UserHasAccessToSubjectAsync(
                subject.Id, "user1");

            Assert.False(result);
        }
    }
}

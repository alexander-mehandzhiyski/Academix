
using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core;
using Academix.Web.ViewModels.Exam;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Academix.Tests
{
    public class ExamServiceTests
    {
        private static ApplicationDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static async Task<(ApplicationDbContext Context, Subject Subject)>
            CreateContextWithSubjectAsync()
        {
            var context = CreateDbContext();

            var subject = new Subject
            {
                Id = 1,
                Name = "Mathematics",
                Description = "Math subject"
            };

            context.Subjects.Add(subject);

            context.UsersSubjects.Add(new UserSubject
            {
                UserId = "user1",
                SubjectId = subject.Id
            });

            await context.SaveChangesAsync();

            return (context, subject);
        }

        private static Exam CreateExam(int id, string userId, int subjectId)
        {
            return new Exam
            {
                Id = id,
                Title = "Math Exam",
                Grade = 5.50m,
                ExamDate = DateTime.Now.AddDays(10),
                SubjectId = subjectId,
                UserId = userId
            };
        }

        [Fact]
        public async Task CreateExamAsync_WithValidData_ShouldCreateExam()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Final Exam",
                Grade = 5.50m,
                ExamDate = DateTime.Now.AddDays(10),
                SubjectId = subject.Id
            };

            var result = await service.CreateExamAsync(model, "user1");

            Assert.True(result);
            Assert.Single(await context.Exams.ToListAsync());

            var exam = await context.Exams.FirstAsync();

            Assert.Equal("Final Exam", exam.Title);
            Assert.Equal(5.50m, exam.Grade);
            Assert.Equal("user1", exam.UserId);
            Assert.Equal(subject.Id, exam.SubjectId);
        }

        [Fact]
        public async Task CreateExamAsync_WithoutSubjectAccess_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Final Exam",
                Grade = 5.50m,
                ExamDate = DateTime.Now.AddDays(10),
                SubjectId = subject.Id
            };

            var result = await service.CreateExamAsync(model, "user2");

            Assert.False(result);
            Assert.Empty(await context.Exams.ToListAsync());
        }

        [Fact]
        public async Task CreateExamAsync_WithPastDate_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Past Exam",
                Grade = 5.00m,
                ExamDate = DateTime.Now.AddDays(-1),
                SubjectId = subject.Id
            };

            var result = await service.CreateExamAsync(model, "user1");

            Assert.False(result);
            Assert.Empty(await context.Exams.ToListAsync());
        }

        [Fact]
        public async Task DeleteExamAsync_WithOwnedExam_ShouldDeleteExam()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var result = await service.DeleteExamAsync(1, "user1");

            Assert.True(result);
            Assert.Empty(await context.Exams.ToListAsync());
        }

        [Fact]
        public async Task DeleteExamAsync_WithAnotherUsersExam_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var result = await service.DeleteExamAsync(1, "user2");

            Assert.False(result);
            Assert.Single(await context.Exams.ToListAsync());
        }

        [Fact]
        public async Task DeleteExamAsync_WithoutSubjectAccess_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.UsersSubjects.RemoveRange(context.UsersSubjects);
            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var result = await service.DeleteExamAsync(1, "user1");

            Assert.False(result);
            Assert.Single(await context.Exams.ToListAsync());
        }

        [Fact]
        public async Task EditExamAsync_WithValidData_ShouldUpdateExam()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Updated Exam",
                Grade = 6.00m,
                ExamDate = DateTime.Now.AddDays(20),
                SubjectId = subject.Id
            };

            var result = await service.EditExamAsync(1, model, "user1");

            Assert.True(result);

            var exam = await context.Exams.FirstAsync();

            Assert.Equal("Updated Exam", exam.Title);
            Assert.Equal(6.00m, exam.Grade);
        }

        [Fact]
        public async Task EditExamAsync_WithAnotherUsersExam_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Updated Exam",
                Grade = 6.00m,
                ExamDate = DateTime.Now.AddDays(20),
                SubjectId = subject.Id
            };

            var result = await service.EditExamAsync(1, model, "user2");

            Assert.False(result);
            Assert.Equal("Math Exam", (await context.Exams.FirstAsync()).Title);
        }

        [Fact]
        public async Task EditExamAsync_WithDifferentSubject_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Subjects.Add(new Subject
            {
                Id = 2,
                Name = "Physics",
                Description = "Physics subject"
            });

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Updated Exam",
                Grade = 6.00m,
                ExamDate = DateTime.Now.AddDays(20),
                SubjectId = 2
            };

            var result = await service.EditExamAsync(1, model, "user1");

            Assert.False(result);
            Assert.Equal("Math Exam", (await context.Exams.FirstAsync()).Title);
        }

        [Fact]
        public async Task EditExamAsync_WithPastDate_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var model = new ExamInputModel
            {
                Title = "Updated Exam",
                Grade = 6.00m,
                ExamDate = DateTime.Now.AddDays(-1),
                SubjectId = subject.Id
            };

            var result = await service.EditExamAsync(1, model, "user1");

            Assert.False(result);
            Assert.Equal("Math Exam", (await context.Exams.FirstAsync()).Title);
        }

        [Fact]
        public async Task GetExamByIdAsync_WithOwnedExam_ShouldReturnExam()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var result = await service.GetExamByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Math Exam", result.Title);
            Assert.Equal("Mathematics", result.SubjectName);
        }

        [Fact]
        public async Task GetExamByIdAsync_WithAnotherUsersExam_ShouldReturnNull()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.Add(CreateExam(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var result = await service.GetExamByIdAsync(1, "user2");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetExamsBySubjectAsync_WithAccess_ShouldReturnUsersExams()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.Exams.AddRange(
                CreateExam(1, "user1", subject.Id),
                CreateExam(2, "user2", subject.Id));

            await context.SaveChangesAsync();

            var service = new ExamService(context);

            var result = (await service.GetExamsBySubjectAsync(subject.Id, "user1")).ToList();

            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
            Assert.Equal("Mathematics", result[0].SubjectName);
        }

        [Fact]
        public async Task GetExamsBySubjectAsync_WithoutAccess_ShouldReturnEmptyCollection()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new ExamService(context);

            var result = await service.GetExamsBySubjectAsync(subject.Id, "user2");

            Assert.Empty(result);
        }

        [Fact]
        public async Task UserHasAccessToSubjectAsync_WithAccess_ShouldReturnTrue()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new ExamService(context);

            var result = await service.UserHasAccessToSubjectAsync(subject.Id, "user1");

            Assert.True(result);
        }

        [Fact]
        public async Task UserHasAccessToSubjectAsync_WithoutAccess_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new ExamService(context);

            var result = await service.UserHasAccessToSubjectAsync(subject.Id, "user2");

            Assert.False(result);
        }
    }
}

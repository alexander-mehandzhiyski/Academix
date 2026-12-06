
using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core;
using Academix.Web.ViewModels.StudyNote;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Academix.Tests
{
    public class StudyNoteServiceTests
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

        private static StudyNote CreateNote(int id, string userId, int subjectId)
        {
            return new StudyNote
            {
                Id = id,
                Title = "Test note",
                Content = "Test content",
                SubjectId = subjectId,
                UserId = userId,
                CreatedOn = DateTime.UtcNow
            };
        }

        [Fact]
        public async Task CreateNoteAsync_WithAccess_ShouldCreateNote()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new StudyNoteService(context);

            var model = new StudyNoteInputModel
            {
                Title = "New note",
                Content = "Some content",
                SubjectId = subject.Id
            };

            var result = await service.CreateNoteAsync(model, "user1");

            Assert.True(result);
            Assert.Equal(1, await context.StudyNotes.CountAsync());

            var note = await context.StudyNotes.FirstAsync();

            Assert.Equal("New note", note.Title);
            Assert.Equal("Some content", note.Content);
            Assert.Equal("user1", note.UserId);
            Assert.Equal(subject.Id, note.SubjectId);
            Assert.NotEqual(default, note.CreatedOn);
        }

        [Fact]
        public async Task CreateNoteAsync_WithoutAccess_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();
            var service = new StudyNoteService(context);

            var model = new StudyNoteInputModel
            {
                Title = "New note",
                Content = "Some content",
                SubjectId = subject.Id
            };

            var result = await service.CreateNoteAsync(model, "user2");

            Assert.False(result);
            Assert.Empty(await context.StudyNotes.ToListAsync());
        }

        [Fact]
        public async Task DeleteNoteAsync_WithExistingNote_ShouldDeleteNote()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var result = await service.DeleteNoteAsync(1, "user1");

            Assert.True(result);
            Assert.Empty(await context.StudyNotes.ToListAsync());
        }

        [Fact]
        public async Task DeleteNoteAsync_WithAnotherUsersNote_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var result = await service.DeleteNoteAsync(1, "user2");

            Assert.False(result);
            Assert.Single(await context.StudyNotes.ToListAsync());
        }

        [Fact]
        public async Task DeleteNoteAsync_WithNonExistingNote_ShouldReturnFalse()
        {
            var context = CreateDbContext();
            var service = new StudyNoteService(context);

            var result = await service.DeleteNoteAsync(999, "user1");

            Assert.False(result);
        }

        [Fact]
        public async Task EditNoteAsync_WithValidData_ShouldUpdateNote()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var model = new StudyNoteInputModel
            {
                Title = "Updated title",
                Content = "Updated content",
                SubjectId = subject.Id
            };

            var result = await service.EditNoteAsync(1, model, "user1");

            Assert.True(result);

            var updatedNote = await context.StudyNotes.FirstAsync();

            Assert.Equal("Updated title", updatedNote.Title);
            Assert.Equal("Updated content", updatedNote.Content);
            Assert.NotNull(updatedNote.ModifiedOn);
        }

        [Fact]
        public async Task EditNoteAsync_WithAnotherUsersNote_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var model = new StudyNoteInputModel
            {
                Title = "Updated title",
                Content = "Updated content",
                SubjectId = subject.Id
            };

            var result = await service.EditNoteAsync(1, model, "user2");

            Assert.False(result);
            Assert.Equal("Test note", (await context.StudyNotes.FirstAsync()).Title);
        }

        [Fact]
        public async Task EditNoteAsync_WithoutAccessToNewSubject_ShouldReturnFalse()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));

            context.Subjects.Add(new Subject
            {
                Id = 2,
                Name = "Physics",
                Description = "Physics subject"
            });

            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var model = new StudyNoteInputModel
            {
                Title = "Updated title",
                Content = "Updated content",
                SubjectId = 2
            };

            var result = await service.EditNoteAsync(1, model, "user1");

            Assert.False(result);
            Assert.Equal("Test note", (await context.StudyNotes.FirstAsync()).Title);
        }

        [Fact]
        public async Task GetMyNotesAsync_ShouldReturnOnlyUsersNotes()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.AddRange(
                CreateNote(1, "user1", subject.Id),
                CreateNote(2, "user2", subject.Id));

            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var result = (await service.GetMyNotesAsync("user1")).ToList();

            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
            Assert.Equal("Test note", result[0].Title);
            Assert.Equal("Mathematics", result[0].SubjectName);
        }

        [Fact]
        public async Task GetNoteByIdAsync_WithOwnedNote_ShouldReturnNote()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var result = await service.GetNoteByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test note", result.Title);
            Assert.Equal("Test content", result.Content);
            Assert.Equal("Mathematics", result.SubjectName);
            Assert.Equal(subject.Id, result.SubjectId);
        }

        [Fact]
        public async Task GetNoteByIdAsync_WithAnotherUsersNote_ShouldReturnNull()
        {
            var (context, subject) = await CreateContextWithSubjectAsync();

            context.StudyNotes.Add(CreateNote(1, "user1", subject.Id));
            await context.SaveChangesAsync();

            var service = new StudyNoteService(context);

            var result = await service.GetNoteByIdAsync(1, "user2");

            Assert.Null(result);
        }
    }
}

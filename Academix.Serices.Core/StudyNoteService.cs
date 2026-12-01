using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.StudyNote;
using Microsoft.EntityFrameworkCore;

namespace Academix.Serices.Core
{
    public class StudyNoteService : IStudyNoteService
    {
        private readonly ApplicationDbContext dbContext;

        public StudyNoteService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<bool> CreateNoteAsync(StudyNoteInputModel model, string userId)
        {
            bool hasAccess = await dbContext.UsersSubjects.AnyAsync(us => us.UserId == userId && us.SubjectId == model.SubjectId);
            if (!hasAccess)
            {
                return false;
            }

            var note = new StudyNote
            {
                Title = model.Title,
                Content = model.Content,
                SubjectId = model.SubjectId,
                UserId = userId,
                CreatedOn = DateTime.UtcNow,
            };

            dbContext.StudyNotes.Add(note);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteNoteAsync(int noteId, string userId)
        {
            StudyNote? note = await dbContext.StudyNotes
                .FirstOrDefaultAsync(sn => sn.Id == noteId && sn.UserId == userId);

            if(note == null)
            {
                return false;
            }

            dbContext.StudyNotes.Remove(note);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EditNoteAsync(int noteId, StudyNoteInputModel model, string userId)
        {
            StudyNote? note = await dbContext.StudyNotes
                .FirstOrDefaultAsync(sn => sn.Id == noteId && sn.UserId == userId);

            if (note == null)
            {
                return false;
            }

            bool hasAccess = await dbContext.UsersSubjects.AnyAsync(us => us.UserId == userId && us.SubjectId == model.SubjectId);
            if (!hasAccess)
            {
                return false;
            }

            note.Title = model.Title;
            note.Content = model.Content;
            note.SubjectId = model.SubjectId;
            note.ModifiedOn = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<StudyNoteViewModel>> GetMyNotesAsync(string userId)
        {
            return await dbContext.StudyNotes
                .AsNoTracking()
                .Where(sn => sn.UserId == userId)
                .Select(sn => new StudyNoteViewModel
                {
                    Id = sn.Id,
                    Title = sn.Title,
                    SubjectName = sn.Subject.Name,
                    CreatedOn = sn.CreatedOn,
                    ModifiedOn = sn.ModifiedOn
                })
                .ToListAsync();
        }

        public async Task<StudyNoteDetailsViewModel?> GetNoteByIdAsync(int noteId, string userId)
        {
            return await dbContext.StudyNotes
                .AsNoTracking()
                .Where(sn => sn.Id == noteId && sn.UserId == userId)
                .Select(sn => new StudyNoteDetailsViewModel
                {
                    Id = sn.Id,
                    Title = sn.Title,
                    Content = sn.Content,
                    SubjectId = sn.SubjectId,
                    SubjectName = sn.Subject.Name,
                    CreatedOn = sn.CreatedOn,
                    ModifiedOn = sn.ModifiedOn
                })
                .FirstOrDefaultAsync();
        }
    }
}

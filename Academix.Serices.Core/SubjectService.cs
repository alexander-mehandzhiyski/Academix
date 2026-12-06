using Academix.Data;
using Academix.Data.Models;
using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.Subject;
using Microsoft.EntityFrameworkCore;

namespace Academix.Serices.Core
{
    public class SubjectService : ISubjectService
    {
        private readonly ApplicationDbContext dbContext;
        public SubjectService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<SubjectViewModel?> GetSubjectByIdAsync(int subjectId, string userId)
        {
            return await dbContext.UsersSubjects
                .Where(s=>s.SubjectId == subjectId && s.UserId == userId)
                .Select(s=> new SubjectViewModel
                {
                    Id = s.Subject.Id,
                    Name = s.Subject.Name,
                    Description = s.Subject.Description ?? string.Empty,
                    IsAdded = userId != null &&
                        dbContext.UsersSubjects.Any(us =>
                            us.SubjectId == s.SubjectId &&
                            us.UserId == userId)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<SubjectViewModel>> GetCatalogSubjectsAsync(string? userId)
        {
            return await dbContext.Subjects
                .Select(s => new SubjectViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description ?? string.Empty,
                    IsAdded = userId != null &&
                        dbContext.UsersSubjects.Any(us =>
                            us.SubjectId == s.Id &&
                            us.UserId == userId)
                })
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<SubjectViewModel>> GetMySubjectsAsync(string userId)
        {
            return await dbContext.UsersSubjects
                .Include(us => us.Subject)
                .Where(us => us.UserId == userId)
                .Select(us => new SubjectViewModel
                {
                    Id = us.Subject.Id,
                    Name = us.Subject.Name,
                    Description = us.Subject.Description ?? string.Empty,
                    IsAdded = true
                })
                .OrderBy(s => s.Name)
                .ThenBy(s => s.Id)
                .ToListAsync();
        }

        public async Task<bool> AddSubjectToMySubjectsAsync(int subjectId, string userId)
        {
            bool subjectExists = await dbContext.Subjects.AnyAsync(s => s.Id == subjectId);

            if(!subjectExists)
            {
                return false;
            }

            bool isAlreadyAdded = await dbContext.UsersSubjects.AnyAsync(us => us.SubjectId == subjectId && us.UserId == userId);

            if(isAlreadyAdded)
            {
                return false;
            }

            UserSubject userSubject = new UserSubject
            {
                UserId = userId,
                SubjectId = subjectId
            };

            await dbContext.UsersSubjects.AddAsync(userSubject);

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveSubjectFromMySubjectsAsync(int subjectId, string userId)
        {
            var userSubject = await dbContext.UsersSubjects
                .FirstOrDefaultAsync(us => us.UserId == userId && us.SubjectId == subjectId);

            if(userSubject == null)
            {
                return false;
            }

            dbContext.UsersSubjects.Remove(userSubject);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<SubjectViewModel>> GetAllSubjectsForAdminAsync()
        {
            return await dbContext.Subjects
                .AsNoTracking()
                .Select(s => new SubjectViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description ?? string.Empty,
                    IsAdded = false
                })
                .ToListAsync();
        }

        public async Task<bool> CreateSubjectAsync(SubjectInputModel model)
        {
            bool exists = await dbContext.Subjects.AnyAsync(s => s.Name.ToLower() == model.Name.Trim().ToLower());

            if (exists)
            {
                return false;
            }

            Subject subject = new Subject
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim()
            };

            await dbContext.Subjects.AddAsync(subject);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EditSubjectAsync(int subjectId, SubjectInputModel model)
        {
            Subject? subject = await dbContext.Subjects.FirstOrDefaultAsync(s => s.Id == subjectId);

            if (subject == null)
            {
                return false;
            }

            bool duplicateName = await dbContext.Subjects
                .AnyAsync(s => s.Id != subjectId 
                && s.Name.ToLower() == model.Name.Trim().ToLower());

            if(duplicateName)
            {
                return false;
            }

            subject.Name = model.Name.Trim();
            subject.Description = model.Description?.Trim();

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteSubjectAsync(int subjectId)
        {
            Subject? subject = await dbContext.Subjects.FirstOrDefaultAsync(s => s.Id == subjectId);

            if (subject == null)
            {
                return false;
            }

            bool hasDependencies = await dbContext.UsersSubjects.AnyAsync(us => us.SubjectId == subjectId)
                || await dbContext.StudyTasks.AnyAsync(st => st.SubjectId == subjectId)
                || await dbContext.StudyNotes.AnyAsync(sn => sn.SubjectId == subjectId);

            if (hasDependencies)
            {
                return false;
            }

            dbContext.Subjects.Remove(subject);
            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}

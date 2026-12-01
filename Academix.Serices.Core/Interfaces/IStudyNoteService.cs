using Academix.Web.ViewModels.StudyNote;

namespace Academix.Serices.Core.Interfaces
{
    public interface IStudyNoteService
    {
        Task<IEnumerable<StudyNoteViewModel>> GetMyNotesAsync(string userId);

        Task<StudyNoteDetailsViewModel?> GetNoteByIdAsync(
            int noteId,
            string userId);

        Task<bool> CreateNoteAsync(
            StudyNoteInputModel model,
            string userId);

        Task<bool> EditNoteAsync(
            int noteId,
            StudyNoteInputModel model,
            string userId);

        Task<bool> DeleteNoteAsync(
            int noteId,
            string userId);
    }
}

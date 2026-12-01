using System.ComponentModel.DataAnnotations;
using static Academix.GCommon.DomainValidation.EntityValidationConstants.StudyNote;

namespace Academix.Web.ViewModels.StudyNote
{
    public class StudyNoteInputModel
    {
        [Required]
        [StringLength(StudyNoteTitleMaxLength, MinimumLength = StudyNoteTitleMinLength)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(StudyNoteContentMaxLength, MinimumLength = StudyNoteContentMinLength)]
        public string Content { get; set; } = null!;

        public int SubjectId { get; set; }
    }
}

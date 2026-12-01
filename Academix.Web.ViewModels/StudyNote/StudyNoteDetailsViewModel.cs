namespace Academix.Web.ViewModels.StudyNote
{
    public class StudyNoteDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int SubjectId { get; set; }

        public string SubjectName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}

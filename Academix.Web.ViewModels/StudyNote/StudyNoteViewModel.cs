namespace Academix.Web.ViewModels.StudyNote
{
    public class StudyNoteViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string SubjectName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}

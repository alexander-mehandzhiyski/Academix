using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Academix.GCommon.DomainValidation.EntityValidationConstants.StudyNote;

namespace Academix.Data.Models
{
    public class StudyNote
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(StudyNoteTitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(StudyNoteContentMaxLength)]
        public string Content { get; set; } = null!;

        [Column(TypeName = "smalldatetime")]
        public DateTime CreatedOn { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifiedOn { get; set; }

        [ForeignKey(nameof(Subject))]
        public int SubjectId { get; set; }

        public virtual Subject Subject { get; set; } = null!;

        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = null!;

        public virtual IdentityUser User { get; set; } = null!;
    }
}

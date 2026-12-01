using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.StudyNote;
using Microsoft.AspNetCore.Mvc;

namespace Academix.Web.Controllers
{
    public class StudyNoteController : BaseController
    {
        private readonly IStudyNoteService studyNoteService;

        public StudyNoteController(IStudyNoteService studyNoteService)
        {
            this.studyNoteService = studyNoteService;
        }

        [HttpGet]
        public async Task<IActionResult> MyNotes()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            IEnumerable<StudyNoteViewModel> notes = await studyNoteService.GetMyNotesAsync(userId);

            return View(notes);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int noteId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            StudyNoteDetailsViewModel? note = await studyNoteService.GetNoteByIdAsync(noteId, userId);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int subjectId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            StudyNoteInputModel inputModel = new StudyNoteInputModel
            {
                SubjectId = subjectId
            };

            return View(inputModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudyNoteInputModel inputModel)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }
            
            bool result = await studyNoteService.CreateNoteAsync(inputModel, userId);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create the note.");
                return View(inputModel);
            }

            return RedirectToAction("MyNotes");
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromQuery] int noteId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            StudyNoteDetailsViewModel? note = await studyNoteService.GetNoteByIdAsync(noteId, userId);

            if (note == null)
            {
                return NotFound();
            }

            StudyNoteInputModel inputModel = new StudyNoteInputModel
            {
                Title = note.Title,
                Content = note.Content,
                SubjectId = note.SubjectId
            };

            ViewBag.NoteId = note.Id;

            return View(inputModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int noteId, StudyNoteInputModel inputModel)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.NoteId = noteId;

                return View(inputModel);
            }

            bool result = await studyNoteService.EditNoteAsync(noteId, inputModel, userId);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to edit the note.");
                ViewBag.NoteId = noteId;

                return View(inputModel);
            }

            return RedirectToAction("Details", new { noteId = noteId });
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromQuery] int noteId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            StudyNoteDetailsViewModel? note = await studyNoteService.GetNoteByIdAsync(noteId, userId);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int noteId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            StudyNoteDetailsViewModel? note = await studyNoteService.GetNoteByIdAsync(noteId, userId);

            if(note == null)
            {
                return NotFound();
            }

            bool result = await studyNoteService.DeleteNoteAsync(noteId, userId);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to delete the note.");
                return RedirectToAction("Delete", new { noteId = noteId });
            }

            return RedirectToAction("MyNotes");
        }
    }
}

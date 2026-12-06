using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.Subject;
using Microsoft.AspNetCore.Mvc;

namespace Academix.Web.Areas.Admin.Controllers
{
    public class SubjectsController : BaseAdminController
    {
        private readonly ISubjectService subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            this.subjectService = subjectService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<SubjectViewModel> subjects = await subjectService.GetAllSubjectsForAdminAsync();

            return View(subjects);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SubjectInputModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SubjectInputModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            bool created = await subjectService.CreateSubjectAsync(model);

            if(!created)
            {
                ModelState.AddModelError(string.Empty, "Failed to create subject.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Subject created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            IEnumerable<SubjectViewModel> subjects =
                await subjectService.GetAllSubjectsForAdminAsync();

            SubjectViewModel? subject =
                subjects.FirstOrDefault(s => s.Id == id);

            if (subject == null)
            {
                return NotFound();
            }

            SubjectInputModel model = new SubjectInputModel
            {
                Name = subject.Name,
                Description = subject.Description
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, SubjectInputModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool edited = await subjectService.EditSubjectAsync(id, model);

            if (!edited)
            {
                ModelState.AddModelError(string.Empty, "Failed to edit subject.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Subject edited successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            IEnumerable<SubjectViewModel> subjects =
                await subjectService.GetAllSubjectsForAdminAsync();

            SubjectViewModel? subject =
                subjects.FirstOrDefault(s => s.Id == id);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await subjectService.DeleteSubjectAsync(id);

            if (!deleted)
            {
                TempData["ErrorMessage"] = "The subject could not be deleted because it does not exist or is being used.";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Subject deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}

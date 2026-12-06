using Microsoft.AspNetCore.Mvc;

namespace Academix.Web.Areas.Admin.Controllers
{
    public class SubjectsController : BaseAdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

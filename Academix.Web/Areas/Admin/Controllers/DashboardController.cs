using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Academix.Web.Areas.Admin.Controllers
{
    public class DashboardController : BaseAdminController
    {
        private readonly IAdminService adminService;

        public DashboardController(IAdminService adminService)
        {
            this.adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            AdminDashboardViewModel dashboardData = await adminService.GetDashboardDataAsync();

            return View(dashboardData);
        }
    }
}

using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Academix.Web.Areas.Admin.Controllers
{
    public class UsersController : BaseAdminController
    {
        private readonly IAdminService adminService;

        public UsersController(IAdminService adminService)
        {
            this.adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, int page = 1)
        {
            const int pageSize = 10;

            if(page < 1)
            {
                page = 1;
            }

            AdminUsersViewModel users = await adminService.GetAllUsersAsync(searchTerm, page, pageSize);

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            string? currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if(string.IsNullOrEmpty(currentAdminId))
            {
                return Forbid();
            }

            bool isSuccessful = await adminService.ChangeUserRoleAsync(userId, newRole, currentAdminId);

            if(!isSuccessful)
            {
                TempData["ErrorMessage"] = "Failed to change user role.";

                return RedirectToAction("Index");
            }

            TempData["SuccessMessage"] = "User role changed successfully.";

            return RedirectToAction("Index");
        }
    }
}

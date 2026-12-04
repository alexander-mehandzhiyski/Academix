using Academix.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Serices.Core.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardViewModel> GetDashboardDataAsync();

        Task<AdminUsersViewModel> GetAllUsersAsync(string? searchTerm, int page, int pageSize);

        Task<bool> ChangeUserRoleAsync(string userId, string newRole, string currentAdminId);
    }
}

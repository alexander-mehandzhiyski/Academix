using Academix.Data;
using Academix.Serices.Core.Interfaces;
using Academix.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Serices.Core
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<IdentityUser> userManager;

        public AdminService(ApplicationDbContext dbContext, UserManager<IdentityUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public async Task<AdminUsersViewModel> GetAllUsersAsync(string? searchTerm, int page, int pageSize)
        {
            IQueryable<IdentityUser> usersQuery = userManager.Users;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                usersQuery = usersQuery.Where(u =>
                    u.Email != null &&
                    u.Email.Contains(searchTerm));
            }

            int totalUsers = await usersQuery.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalUsers / pageSize);

            List<IdentityUser> users = await usersQuery
                .OrderBy(u => u.Email)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            List<AdminUserViewModel> userViewModels = new();

            foreach (IdentityUser user in users)
            {
                IList<string> roles = await userManager.GetRolesAsync(user);

                userViewModels.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? "No role"
                });
            }

            return new AdminUsersViewModel
            {
                Users = userViewModels,
                SearchTerm = searchTerm,
                CurrentPage = page,
                TotalPages = totalPages
            };
        }

        public async Task<AdminDashboardViewModel> GetDashboardDataAsync()
        {
            return new AdminDashboardViewModel
            {
                TotalUsers = await userManager.Users.CountAsync(),
                TotalSubjects = await dbContext.Subjects.CountAsync(),
                TotalStudyTasks = await dbContext.StudyTasks.CountAsync(),
                TotalExams = await dbContext.Exams.CountAsync(),
                TotalStudyNotes = await dbContext.StudyNotes.CountAsync()
            };
        }
    }
}

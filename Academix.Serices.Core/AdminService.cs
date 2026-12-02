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

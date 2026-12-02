using Academix.Serices.Core;
using Academix.Serices.Core.Interfaces;

namespace Academix.Web.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ISubjectService, SubjectService>();
            services.AddScoped<IStudyTaskService, StudyTaskService>();
            services.AddScoped<IExamService, ExamService>();
            services.AddScoped<IStudyNoteService, StudyNoteService>();
            services.AddScoped<IAdminService, AdminService>();

            return services;
        }
    }
}

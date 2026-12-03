using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Web.ViewModels.Admin
{
    public class AdminUsersViewModel
    {
        public IEnumerable<AdminUserViewModel> Users { get; set; }
            =new List<AdminUserViewModel>();

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}

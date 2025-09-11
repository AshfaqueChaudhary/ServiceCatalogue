using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Models.Dtos.User
{
    public class UserVM
    {
        public IEnumerable<SelectListItem> UserTypeOptions { get; set; } = Enumerable.Empty<SelectListItem>();
    }
} 
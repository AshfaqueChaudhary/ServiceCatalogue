using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Models.Dtos.Account
{
    public class AccountVM
    {
        public IEnumerable<SelectListItem> ServerOptions { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> ApplicationOptions { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}

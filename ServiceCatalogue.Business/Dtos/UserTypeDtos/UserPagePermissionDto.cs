using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.UserTypeDtos
{
    public class UserPagePermissionDto
    {
        public int PageId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}

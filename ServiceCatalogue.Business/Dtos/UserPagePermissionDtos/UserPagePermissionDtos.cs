using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.UserPagePermissionDtos
{
    public class UserPagePermissionReadDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public int? UserTypeId { get; set; }
        public string? UserTypeName { get; set; }
        public int PageId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string? LastUpdatedBy { get; set; }
    }

    public class UserPagePermissionCreateDto
    {
        public int? UserId { get; set; }
        public int? UserTypeId { get; set; }

        [Required]
        public int PageId { get; set; }

        public bool CanView { get; set; } = true;
        public bool CanCreate { get; set; } = false;
        public bool CanEdit { get; set; } = false;
        public bool CanDelete { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public string? CreatedBy { get; set; }
    }

    public class UserPagePermissionUpdateDto
    {
        [Required]
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? UserTypeId { get; set; }

        [Required]
        public int PageId { get; set; }

        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool IsActive { get; set; }
        public string? LastUpdatedBy { get; set; }
    }

    public class UserTypePagePermissionDto
    {
        public int UserTypeId { get; set; }
        public string UserTypeName { get; set; } = string.Empty;
        public List<PagePermissionDto> PagePermissions { get; set; } = new List<PagePermissionDto>();
    }

    public class PagePermissionDto
    {
        public int PageId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool IsMainMenu { get; set; }
        public int DisplayOrder { get; set; }
    }
}
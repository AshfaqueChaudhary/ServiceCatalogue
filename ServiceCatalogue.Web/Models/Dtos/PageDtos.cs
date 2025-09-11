namespace ServiceCatalogue.Web.Models.Dtos
{
    public class PageReadDto
    {
        public int Id { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public int? ParentPageId { get; set; }
        public string? ParentPageName { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsMainMenu { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastUpdatedDate { get; set; }
        public string? LastUpdatedBy { get; set; }
        public int ChildPagesCount { get; set; }
        public int PermissionsCount { get; set; }
    }

    public class PageCreateDto
    {
        public string PageName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public int? ParentPageId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsMainMenu { get; set; } = true;
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class PageUpdateDto
    {
        public int Id { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public int? ParentPageId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsMainMenu { get; set; }
        public string? LastUpdatedBy { get; set; }
    }

    public class PageDropdownDto
    {
        public int Value { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsMainMenu { get; set; }
        public int Level { get; set; }
    }

    public class PagePermissionsDto
    {
        public int PageId { get; set; }
        public List<UserTypePermissionDto> UserTypePermissions { get; set; } = new List<UserTypePermissionDto>();
    }

    public class UserTypePermissionDto
    {
        public int UserTypeId { get; set; }
        public string UserTypeName { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
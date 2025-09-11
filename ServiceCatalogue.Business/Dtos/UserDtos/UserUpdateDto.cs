using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.UserDtos
{
    public class UserUpdateDto
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(100, ErrorMessage = "Username cannot exceed 100 characters")]
        public string UserName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Password cannot exceed 100 characters")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(250, ErrorMessage = "Employee name cannot exceed 250 characters")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "User type is required")]
        public int TypeID { get; set; }

        public bool Valid { get; set; } = true;

        // Enhanced user management properties
        public bool UseActiveDirectoryAuth { get; set; } = true;
        public int TokenExpiryMinutes { get; set; } = 60;
        public string? LastUpdatedBy { get; set; }
    }
}

namespace ServiceCatalogue.Business.Dtos.UserDtos
{
    public class UserReadDto
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int? TypeID { get; set; }
        public string? UserTypeName { get; set; }
        public bool? Valid { get; set; }

        // Enhanced user management properties
        public bool UseActiveDirectoryAuth { get; set; }
        public int TokenExpiryMinutes { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string? LastUpdatedBy { get; set; }
    }
}

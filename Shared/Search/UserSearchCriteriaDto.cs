namespace ServiceCatalogue.Shared.Search
{
    public class UserSearchCriteriaDto
    {
        public string? UserName { get; set; }
        public string? EmployeeName { get; set; }
        public int? TypeID { get; set; }
        public int? TokenExpiryMinutes { get; set; }
        public bool? UseActiveDirectoryAuth { get; set; }
        public bool? Valid { get; set; }
    }
}

namespace ServiceCatalogue.Web.Models.Dtos.Auth
{
    public class AuthModelDto
    {
        public int UserID { get; set; }
        public string? UserName { get; set; }
        public string? EmployeeName { get; set; }
        public int? TypeID { get; set; }
        public string? UserTypeName { get; set; } // Add this property
        public bool? Valid { get; set; }
        public string Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }
    }
}

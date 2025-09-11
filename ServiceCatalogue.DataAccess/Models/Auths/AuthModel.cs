namespace ServiceCatalogue.DataAccess.Models.Auths
{
    public class AuthModel
    {
        public int UserID { get; set; }
        public string? UserName { get; set; }
        public string? EmployeeName { get; set; }
        public int? TypeID { get; set; }
        public bool? Valid { get; set; }
        public string Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }

    }
}

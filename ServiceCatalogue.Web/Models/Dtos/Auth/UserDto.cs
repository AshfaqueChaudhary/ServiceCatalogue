namespace ServiceCatalogue.Web.Models.Dtos.Auth
{
    public class UserDto
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string EmployeeName { get; set; }
        public string userRole { get; set; }
        public bool Valid { get; set; }
    }
}

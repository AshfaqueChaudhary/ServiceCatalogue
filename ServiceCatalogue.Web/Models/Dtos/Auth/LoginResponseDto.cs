namespace ServiceCatalogue.Web.Models.Dtos.Auth
{
    public class LoginResponseDto
    {
        public string message { get; set; }
        public UserDto user { get; set; }
    }
}

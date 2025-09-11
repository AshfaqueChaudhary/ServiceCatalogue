namespace ServiceCatalogue.Web.Models.Dtos.ServerOS
{
    public class ServerOsDto
    {
        public int Id { get; set; }
        public string ServerOsname { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

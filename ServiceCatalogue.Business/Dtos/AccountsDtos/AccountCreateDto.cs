namespace ServiceCatalogue.Business.Dtos.AccountDtos
{
    public class AccountCreateDto
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public int ServerId { get; set; }
        public int? ApplicationId { get; set; }
    }
}
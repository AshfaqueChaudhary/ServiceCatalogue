namespace ServiceCatalogue.Business.Dtos.DomainDtos
{
    public class DomainCreateDto
    {
        public string DomainName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public int ServerId { get; set; } // Required
        public int? ApplicationId { get; set; } // Nullable
    }
}
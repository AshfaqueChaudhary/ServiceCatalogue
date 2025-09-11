namespace ServiceCatalogue.Shared.Search
{
    public class DomainSearchCriteriaDto
    {
        public string? DomainName { get; set; }
        public string? Description { get; set; }
        public int? ServerId { get; set; }
        public int? ApplicationId { get; set; }
        public bool? IsActive { get; set; }
    }
}

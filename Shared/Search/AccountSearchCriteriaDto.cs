namespace ServiceCatalogue.Shared.Search
{
    public class AccountSearchCriteriaDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? ServerId { get; set; }
        public int? ApplicationId { get; set; }
        public bool? IsActive { get; set; }
    }
}

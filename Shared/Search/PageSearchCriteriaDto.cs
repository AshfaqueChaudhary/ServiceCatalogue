namespace ServiceCatalogue.Shared.Search
{
    public class PageSearchCriteriaDto
    {
        public string? PageName { get; set; }
        public string? PageController { get; set; }
        public string? PageAction { get; set; }
        public string? ParentPage { get; set; }
        public bool? IsMainMenu { get; set; }
        public bool? IsActive { get; set; }
        public string? Description { get; set; }
        public int? ParentPageId { get; set; }
        public string? IconClass { get; set; }
    }
}

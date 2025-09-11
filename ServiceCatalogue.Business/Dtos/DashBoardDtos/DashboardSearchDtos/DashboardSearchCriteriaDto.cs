namespace ServiceCatalogue.Business.Dtos.DashBoardDtos
{
    public class DashboardSearchCriteriaDto
    {
        public List<string> ServerNames { get; set; } = new List<string>();
        public List<string> ServerIPs { get; set; } = new List<string>();
        public List<string> DomainNames { get; set; } = new List<string>();
        public List<string> ApplicationNames { get; set; } = new List<string>();
        public List<int> ApplicationTypeIds { get; set; } = new List<int>();
        public List<string> AccountNames { get; set; } = new List<string>();
        public List<string> ServerOwnerNames { get; set; } = new List<string>();
        public List<string> ApplicationTypeNames { get; set; } = new List<string>();
        public List<string> ServerOsVersions { get; set; } = new List<string>();
        public List<string> ServerZoneNames { get; set; } = new List<string>();
        public List<string> DatabaseNames { get; set; } = new List<string>();
        public List<string> ServerEnvNames { get; set; } = new List<string>();
        public List<string> ServerTypeNames { get; set; } = new List<string>();
        public List<string> ConfigurationSertting { get; set; } = new List<string>();
        public string Description { get; set; }
    }
}
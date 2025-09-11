namespace ServiceCatalogue.Business.Dtos.DashBoardDtos
{
    public class DashboardViewModel
    {
        public int Id { get; set; }
        public string ServerName { get; set; }
        public string ServerIP { get; set; }
        public string AccountName { get; set; }
        public string AccountPassword { get; set; }
        public string ApplicationName { get; set; }
        public int? ApplicationTypeId { get; set; }
        public string ApplicationTypeName { get; set; }
        public string DomainName { get; set; }
        public string ServerOwnerName { get; set; }
        public string ServerOsName { get; set; }
        public string ServerOsVerName { get; set; }
        public string ServerZoneName { get; set; }
        public string DatabaseName { get; set; }
        public string ServerEnvName { get; set; }
        public string ServerTypeName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
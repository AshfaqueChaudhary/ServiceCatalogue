namespace ServiceCatalogue.Business.Dtos.ApiEndpointDtos
{
    public class ApiEndpointReadDto
    {
        public int Id { get; set; }
        public string EndpointName { get; set; } = string.Empty;
        public string EndpointPath { get; set; } = string.Empty;
        public string HttpMethod { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public bool IsActive { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.ApiEndpointDtos
{
    public class ApiEndpointUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string EndpointName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string EndpointPath { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string HttpMethod { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(255)]
        public string? ControllerName { get; set; }

        [StringLength(255)]
        public string? ActionName { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        public int? LastUpdatedBy { get; set; }
    }
}
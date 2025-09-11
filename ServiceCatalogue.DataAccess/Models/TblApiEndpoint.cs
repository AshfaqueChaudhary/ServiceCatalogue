using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.Api.Models
{
    [Index("ApplicationId", Name = "IX_tblApiEndpoints_ApplicationId")]
    public partial class TblApiEndpoint
    {
        [Key]
        public int Id { get; set; }

        [StringLength(255)]
        public string EndpointName { get; set; } = null!;

        [StringLength(500)]
        public string EndpointPath { get; set; } = null!;

        [StringLength(10)]
        public string HttpMethod { get; set; } = null!;

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(255)]
        public string? ControllerName { get; set; }

        [StringLength(255)]
        public string? ActionName { get; set; }

        public bool IsActive { get; set; }

        public int ApplicationId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? LastUpdatedBy { get; set; }

        public DateTime? LastUpdatedDate { get; set; }

        [ForeignKey("ApplicationId")]
        [InverseProperty("tblApiEndpoints")]
        public virtual TblApplication Application { get; set; } = null!;
    }
}
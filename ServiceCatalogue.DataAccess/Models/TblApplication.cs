using ServiceCatalogue.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.Api.Models;

[Index("DomainId", Name = "IX_tblApplications_DomainId")]
public partial class TblApplication
{
    [Key]
    public int Id { get; set; }
    public string AppName { get; set; } = null!;
    public string AppUrl { get; set; } = null!;
    public string AppPort { get; set; } = null!;
    public string AppPool { get; set; } = null!;
    public string? AppDesc { get; set; }
    public int AppType { get; set; }
    public bool IsServiceOnline { get; set; }
    public int? ServerId { get; set; }
    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }
    public int CreatedBy { get; set; }
    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }
    public int? LastUpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public string? AppPhysicalPath { get; set; }
    public int? DomainId { get; set; }
    [ForeignKey("AppType")]
    [InverseProperty("tblApplications")]
    public virtual TblApplicationType AppTypeNavigation { get; set; } = null!;
    [ForeignKey("ServerId")]
    [InverseProperty("tblApplications")]
    public virtual TblServer? Server { get; set; }
    [InverseProperty("Application")]
    public virtual TtblAccount? tblAccount { get; set; }
    [InverseProperty("Application")]
    public virtual ICollection<TblDomain> tblDomains { get; set; } = new List<TblDomain>();
    public virtual ICollection<ConfigurationSettings> ConfigurationSettings { get; set; } = new List<ConfigurationSettings>();// العلاقة One-to-Many مع ConfigurationSettings

    //for DbObjects
    [InverseProperty("Application")]
    public virtual ICollection<TblDBObject> tblDBObjects { get; set; } = new List<TblDBObject>();

    //for API Endpoints
    [InverseProperty("Application")]
    public virtual ICollection<TblApiEndpoint> tblApiEndpoints { get; set; } = new List<TblApiEndpoint>();
}

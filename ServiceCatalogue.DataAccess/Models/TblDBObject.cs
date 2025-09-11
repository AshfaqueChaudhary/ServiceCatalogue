using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.Api.Models;

[Index("DatabaseId", Name = "IX_tblDBObjects_DatabaseId")]
[Index("ApplicationId", Name = "IX_tblDBObjects_ApplicationId")]
[Index("ObjectTypeId", Name = "IX_tblDBObjects_ObjectTypeId")]
public partial class TblDBObject
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string ObjectName { get; set; } = null!;

    public int ObjectTypeId { get; set; }

    [StringLength(100)]
    public string? Schema { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public int DatabaseId { get; set; }

    public int? ApplicationId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? LastUpdatedUser { get; set; }

    public DateTime? LastUpdatedDate { get; set; }

    [ForeignKey("DatabaseId")]
    [InverseProperty("tblDBObjects")]
    public virtual TblDatabase Database { get; set; } = null!;

    [ForeignKey("ApplicationId")]
    [InverseProperty("tblDBObjects")]
    public virtual TblApplication? Application { get; set; }

    [ForeignKey("ObjectTypeId")]
    [InverseProperty("tblDBObjects")]
    public virtual TblDBObjectType ObjectTypeNavigation { get; set; } = null!;
}
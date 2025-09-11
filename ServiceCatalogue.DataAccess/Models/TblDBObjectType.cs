using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.Api.Models;

public partial class TblDBObjectType
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string ObjectTypeName { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? LastUpdatedUser { get; set; }

    public DateTime? LastUpdatedDate { get; set; }

    [InverseProperty("ObjectTypeNavigation")]
    public virtual ICollection<TblDBObject> tblDBObjects { get; set; } = new List<TblDBObject>();
}
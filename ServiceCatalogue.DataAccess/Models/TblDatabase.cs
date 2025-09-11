using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.Api.Models;

public partial class TblDatabase
{
    [Key]
    public int Id { get; set; }

    public string DbName { get; set; } = null!;

    public string? DbDesc { get; set; }

    public int ServerId { get; set; }

    public bool IsActive { get; set; }

    public int DbTypeId { get; set; }

    public bool DbNeedToMoveToRAC { get; set; }

    public bool DbMovedToRAC { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public int? LastUpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    [ForeignKey("ServerId")]
    [InverseProperty("tblDatabases")]
    public virtual TblServer Server { get; set; } = null!;

    //For DObjects
    [InverseProperty("Database")]
    public virtual ICollection<TblDBObject> tblDBObjects { get; set; } = new List<TblDBObject>();
}

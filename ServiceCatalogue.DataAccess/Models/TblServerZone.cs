using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models;

[Table("tblServerZone")]
public partial class TblServerZone
{
    [Key]
    public int Id { get; set; }

    public string ZoneName { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    public int? LastUpdatedBy { get; set; }

    [InverseProperty("ZoneNavigation")]
    public virtual ICollection<TblServer> tblServers { get; set; } = new List<TblServer>();
}

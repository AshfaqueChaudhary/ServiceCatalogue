using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models;

[Table("tblServerType")]
public partial class TblServerType
{
    [Key]
    public int Id { get; set; }

    public string ServerTypeName { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    public int? LastUpdatedUser { get; set; }

    [InverseProperty("ServerTypeNavigation")]
    public virtual ICollection<TblServer> tblServers { get; set; } = new List<TblServer>();
}

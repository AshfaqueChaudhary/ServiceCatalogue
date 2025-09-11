using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models;

[Table("tblServerOSVersion")]
public partial class TblServerOSVersion
{
    [Key]
    public int Id { get; set; }

    public string ServerOSVerName { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public string CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    public string? LastUpdatedUser { get; set; }

    [InverseProperty("OSVersionNavigation")]
    public virtual ICollection<TblServer> tblServers { get; set; } = new List<TblServer>();
}

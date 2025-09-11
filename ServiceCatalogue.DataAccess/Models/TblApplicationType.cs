using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models;

[Table("tblApplicationType")]
public partial class TblApplicationType
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow; // تعيين قيمة افتراضية
    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    public int? LastUpdatedBy { get; set; }

    [InverseProperty("AppTypeNavigation")]
    public virtual ICollection<TblApplication> tblApplications { get; set; } = new List<TblApplication>();
}

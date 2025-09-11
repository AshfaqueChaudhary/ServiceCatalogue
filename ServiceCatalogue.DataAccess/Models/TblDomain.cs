using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models;

[Index("ApplicationId", Name = "IX_tblDomains_ApplicationId")]
[Index("ServerId", Name = "IX_tblDomains_ServerId")]
public partial class TblDomain
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string DomainName { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public int ServerId { get; set; }

    public int? ApplicationId { get; set; }

    [ForeignKey("ApplicationId")]
    [InverseProperty("tblDomains")]
    public virtual TblApplication? Application { get; set; }

    [ForeignKey("ServerId")]
    [InverseProperty("tblDomains")]
    public virtual TblServer Server { get; set; } = null!;
}

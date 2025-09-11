using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models;

[Index("DomainId", Name = "IX_tblServers_DomainId")]
public partial class TblServer
{
    [Key]
    public int Id { get; set; }

    public string ServerName { get; set; } = null!;

    public string ServerIP { get; set; } = null!;

    public int ServerOS { get; set; }

    public int OSVersion { get; set; }

    public int ServerType { get; set; }
    public int? DataBaseId { get; set; }

    public int ServerEnv { get; set; }

    public int Owner { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    public int? LastUpdatedBy { get; set; }

    public int? Zone { get; set; }

    public int? DomainId { get; set; }

    [ForeignKey("OSVersion")]
    [InverseProperty("tblServers")]
    public virtual TblServerOSVersion OSVersionNavigation { get; set; } = null!;

    [ForeignKey("Owner")]
    [InverseProperty("tblServers")]
    public virtual TblServerOwner OwnerNavigation { get; set; } = null!;

    [ForeignKey("ServerEnv")]
    [InverseProperty("tblServers")]
    public virtual TblServerEnv ServerEnvNavigation { get; set; } = null!;

    [ForeignKey("ServerOS")]
    [InverseProperty("tblServers")]
    public virtual TblServerO ServerOSNavigation { get; set; } = null!;

    [ForeignKey("ServerType")]
    [InverseProperty("tblServers")]
    public virtual TblServerType ServerTypeNavigation { get; set; } = null!;

    [ForeignKey("Zone")]
    [InverseProperty("tblServers")]
    public virtual TblServerZone? ZoneNavigation { get; set; }

    [InverseProperty("Server")]
    public virtual ICollection<TtblAccount> tblAccounts { get; set; } = new List<TtblAccount>();

    [InverseProperty("Server")]
    public virtual ICollection<TblApplication> tblApplications { get; set; } = new List<TblApplication>();

    [InverseProperty("Server")]
    public virtual ICollection<TblDatabase> tblDatabases { get; set; } = new List<TblDatabase>();

    [InverseProperty("Server")]
    public virtual ICollection<TblDomain> tblDomains { get; set; } = new List<TblDomain>();



}

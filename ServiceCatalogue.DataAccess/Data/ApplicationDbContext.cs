using ServiceCatalogue.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Models
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserType> UserTypes { get; set; }
        public virtual DbSet<Page> Pages { get; set; }
        public virtual DbSet<UserPagePermission> UserPagePermissions { get; set; }
        public virtual DbSet<TtblAccount> tblAccounts { get; set; }
        public virtual DbSet<TblApplication> tblApplications { get; set; }
        public virtual DbSet<TblApplicationType> tblApplicationTypes { get; set; }
        public virtual DbSet<TblDatabase> tblDatabases { get; set; }
        public virtual DbSet<TblDomain> tblDomains { get; set; }
        public virtual DbSet<TblServer> tblServers { get; set; }
        public virtual DbSet<TblServerEnv> tblServerEnvs { get; set; }
        public virtual DbSet<TblServerO> tblServerOs { get; set; }
        public virtual DbSet<TblServerOSVersion> tblServerOSVersions { get; set; }
        public virtual DbSet<TblServerOwner> tblServerOwners { get; set; }
        public virtual DbSet<TblServerType> tblServerTypes { get; set; }
        public virtual DbSet<TblServerZone> tblServerZones { get; set; }
        public DbSet<ConfigurationSettings> ConfigurationSettings { get; set; }
        public DbSet<EmailSettings> EmailSettings { get; set; }
        public DbSet<EmailConfiguration> EmailConfigurations { get; set; }
        public virtual DbSet<TblDBObject> tblDBObjects { get; set; }
        public virtual DbSet<TblDBObjectType> tblDBObjectTypes { get; set; }
        public virtual DbSet<TblApiEndpoint> tblApiEndpoints { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Use environment-based connection strings
                var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
                string connectionString;

                if (environment == "Production")
                {
                    connectionString = "Server=MYXPS\\SQL2022;Database=ServiceCatalogDB_Dev;User Id=CatalogUser;Password=12345678;TrustServerCertificate=True;";
                }
                else
                {
                    connectionString = "Server=MYXPS\\SQL2022;Database=ServiceCatalogDB_Dev;User Id=CatalogUser;Password=12345678;TrustServerCertificate=True;";
                }

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.UseActiveDirectoryAuth).HasDefaultValue(true);
                entity.Property(e => e.TokenExpiryMinutes).HasDefaultValue(60);
                entity.Property(e => e.Valid).HasDefaultValue(true);

                entity.HasOne(u => u.UserType)
                      .WithMany(ut => ut.Users)
                      .HasForeignKey(u => u.TypeID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure UserType entity
            modelBuilder.Entity<UserType>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // Configure Page entity
            modelBuilder.Entity<Page>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.IsMainMenu).HasDefaultValue(true);

                entity.HasOne(p => p.ParentPage)
                      .WithMany(p => p.ChildPages)
                      .HasForeignKey(p => p.ParentPageId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure UserPagePermission entity
            modelBuilder.Entity<UserPagePermission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CanView).HasDefaultValue(true);
                entity.Property(e => e.CanCreate).HasDefaultValue(false);
                entity.Property(e => e.CanEdit).HasDefaultValue(false);
                entity.Property(e => e.CanDelete).HasDefaultValue(false);

                entity.HasOne(upp => upp.User)
                      .WithMany(u => u.UserPagePermissions)
                      .HasForeignKey(upp => upp.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(upp => upp.UserType)
                      .WithMany(ut => ut.UserPagePermissions)
                      .HasForeignKey(upp => upp.UserTypeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(upp => upp.Page)
                      .WithMany(p => p.UserPagePermissions)
                      .HasForeignKey(upp => upp.PageId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Add unique constraint to prevent duplicate permissions
                entity.HasIndex(e => new { e.UserId, e.UserTypeId, e.PageId }, "IX_UserPagePermissions_Unique")
                      .IsUnique();
            });

            // --- EmailSettings Configuration ---
            modelBuilder.Entity<EmailSettings>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.EmailName, "IX_EmailSettings_EmailName_Unique")
                      .IsUnique()
                      .HasFilter("[EmailName] IS NOT NULL"); // SQL Server specific filter for unique nullable columns
                                                             // Make audit date/user fields nullable in the database
                entity.Property(e => e.ModifiedDate).IsRequired(false);
                entity.Property(e => e.DeletedBy).IsRequired(false);
                entity.Property(e => e.DeletedDate).IsRequired(false);
            });

            // --- ConfigurationSettings Configuration ---
            modelBuilder.Entity<ConfigurationSettings>(entity =>
            {
                entity.HasKey(e => e.Id);
                // Configure relationships
                entity.HasOne(c => c.Application)
                      .WithMany(a => a.ConfigurationSettings)
                      .HasForeignKey(c => c.ApplicationId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deleting TblApplication if ConfigurationSettings exist

                entity.HasOne(c => c.Account)
                      .WithMany(a => a.ConfigurationSettings)
                      .HasForeignKey(c => c.AccountId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deleting TblAccount if ConfigurationSettings exist
            });

            // --- EmailConfiguration (Junction Table) Configuration ---
            modelBuilder.Entity<EmailConfiguration>(entity =>
            {
                entity.HasKey(ec => ec.Id); // Use Id as the primary key

                // Relationship to EmailSettings
                entity.HasOne(ec => ec.EmailSettings)
                      .WithMany(e => e.EmailConfigurations) // The collection navigation property in EmailSettings
                      .HasForeignKey(ec => ec.EmailId)
                      .OnDelete(DeleteBehavior.Cascade); // If an EmailSetting is deleted, delete the link

                // Relationship to ConfigurationSettings
                entity.HasOne(ec => ec.ConfigurationSettings)
                      .WithMany(c => c.EmailConfigurations) // The collection navigation property in ConfigurationSettings
                      .HasForeignKey(ec => ec.ConfigurationId)
                      .OnDelete(DeleteBehavior.Cascade); // If a ConfigurationSetting is deleted, delete the link

                // Optional: Add a composite unique index to prevent duplicate links
                entity.HasIndex(ec => new { ec.EmailId, ec.ConfigurationId }, "IX_EmailConfiguration_Email_Config_Unique")
                      .IsUnique();
            });

            modelBuilder.Entity<TtblAccount>(entity =>
            {
                entity.HasIndex(e => e.ApplicationId, "IX_tblAccounts_ApplicationId")
                    .IsUnique()
                    .HasFilter("([ApplicationId] IS NOT NULL)");

                entity.HasOne(d => d.Application)
                    .WithOne(p => p.tblAccount)
                    .HasForeignKey<TtblAccount>(d => d.ApplicationId)
                    .HasConstraintName("FK_tblAccounts_tblApplications_ApplicationId");
            });

            modelBuilder.Entity<TblApplication>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblApplications");

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.AppTypeNavigation)
                    .WithMany(p => p.tblApplications)
                    .HasForeignKey(d => d.AppType)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblApplications_tblApplicationType");

                entity.HasOne(d => d.Server)
                    .WithMany(p => p.tblApplications)
                    .HasForeignKey(d => d.ServerId)
                    .HasConstraintName("FK_tblApplications_tblServers");
            });

            modelBuilder.Entity<TblApplicationType>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblDatabase>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.Server)
                    .WithMany(p => p.tblDatabases)
                    .HasForeignKey(d => d.ServerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblDatabases_tblServers");
            });

            modelBuilder.Entity<TblDomain>(entity =>
            {
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.Application)
                    .WithMany(p => p.tblDomains)
                    .HasForeignKey(d => d.ApplicationId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_tblDomains_tblApplications");

                entity.HasOne(d => d.Server)
                    .WithMany(p => p.tblDomains)
                    .HasForeignKey(d => d.ServerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblDomains_tblServers");
            });

            modelBuilder.Entity<TblServer>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.OSVersionNavigation)
                    .WithMany(p => p.tblServers)
                    .HasForeignKey(d => d.OSVersion)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblServers_tblServerOSVersion");

                entity.HasOne(d => d.OwnerNavigation)
                    .WithMany(p => p.tblServers)
                    .HasForeignKey(d => d.Owner)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblServers_tblServerOwner");

                entity.HasOne(d => d.ServerEnvNavigation)
                    .WithMany(p => p.tblServers)
                    .HasForeignKey(d => d.ServerEnv)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblServers_tblServerEnv");

                entity.HasOne(d => d.ServerOSNavigation)
                    .WithMany(p => p.tblServers)
                    .HasForeignKey(d => d.ServerOS)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblServers_tblServerOS");

                entity.HasOne(d => d.ServerTypeNavigation)
                    .WithMany(p => p.tblServers)
                    .HasForeignKey(d => d.ServerType)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblServers_tblServerType");

                entity.HasOne(d => d.ZoneNavigation)
                    .WithMany(p => p.tblServers)
                    .HasForeignKey(d => d.Zone)
                    .HasConstraintName("FK_tblServers_tblServerZone");
            });

            modelBuilder.Entity<TblServerEnv>(entity =>
            {
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblServerO>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblServerOSVersion>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblServerOwner>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblServerType>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<TblServerZone>(entity =>
            {
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            //for DB_Objects
            modelBuilder.Entity<TblDBObject>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.Database)
                    .WithMany(p => p.tblDBObjects)
                    .HasForeignKey(d => d.DatabaseId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblDBObjects_tblDatabases");

                entity.HasOne(d => d.Application)
                    .WithMany(p => p.tblDBObjects)
                    .HasForeignKey(d => d.ApplicationId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_tblDBObjects_tblApplications");

                entity.HasOne(d => d.ObjectTypeNavigation)
                    .WithMany(p => p.tblDBObjects)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblDBObjects_tblDBObjectTypes");
            });

            modelBuilder.Entity<TblDBObjectType>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceCatalogue.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class initialSetUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmailSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Emp_No = table.Column<int>(type: "int", nullable: false),
                    Emp_Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedReason = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Controller = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParentPageId = table.Column<int>(type: "int", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsMainMenu = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pages_Pages_ParentPageId",
                        column: x => x.ParentPageId,
                        principalTable: "Pages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblApplicationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblApplicationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblDBObjectTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    LastUpdatedUser = table.Column<int>(type: "int", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDBObjectTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServerEnv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerEnvName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedUser = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServerEnv", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServerOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerOSName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServerOS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServerOSVersion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerOSVerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServerOSVersion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServerOwner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerOwnerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServerOwner", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServerType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedUser = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServerType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServerZone",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZoneName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServerZone", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblServers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServerIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServerOS = table.Column<int>(type: "int", nullable: false),
                    OSVersion = table.Column<int>(type: "int", nullable: false),
                    ServerType = table.Column<int>(type: "int", nullable: false),
                    DataBaseId = table.Column<int>(type: "int", nullable: true),
                    ServerEnv = table.Column<int>(type: "int", nullable: false),
                    Owner = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedBy = table.Column<int>(type: "int", nullable: true),
                    Zone = table.Column<int>(type: "int", nullable: true),
                    DomainId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblServers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblServers_tblServerEnv",
                        column: x => x.ServerEnv,
                        principalTable: "tblServerEnv",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblServers_tblServerOS",
                        column: x => x.ServerOS,
                        principalTable: "tblServerOS",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblServers_tblServerOSVersion",
                        column: x => x.OSVersion,
                        principalTable: "tblServerOSVersion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblServers_tblServerOwner",
                        column: x => x.Owner,
                        principalTable: "tblServerOwner",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblServers_tblServerType",
                        column: x => x.ServerType,
                        principalTable: "tblServerType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblServers_tblServerZone",
                        column: x => x.Zone,
                        principalTable: "tblServerZone",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    EmployeeName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    TypeID = table.Column<int>(type: "int", nullable: true),
                    Valid = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    UseActiveDirectoryAuth = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    TokenExpiryMinutes = table.Column<int>(type: "int", nullable: false, defaultValue: 60),
                    CanAccessDev = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CanAccessProd = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_UserTypes_TypeID",
                        column: x => x.TypeID,
                        principalTable: "UserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppPort = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppPool = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppType = table.Column<int>(type: "int", nullable: false),
                    IsServiceOnline = table.Column<bool>(type: "bit", nullable: false),
                    ServerId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastUpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AppPhysicalPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DomainId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblApplications_tblApplicationType",
                        column: x => x.AppType,
                        principalTable: "tblApplicationType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblApplications_tblServers",
                        column: x => x.ServerId,
                        principalTable: "tblServers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblDatabases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DbName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DbDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServerId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DbTypeId = table.Column<int>(type: "int", nullable: false),
                    DbNeedToMoveToRAC = table.Column<bool>(type: "bit", nullable: false),
                    DbMovedToRAC = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    LastUpdatedBy = table.Column<int>(type: "int", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDatabases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblDatabases_tblServers",
                        column: x => x.ServerId,
                        principalTable: "tblServers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserPagePermissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserTypeId = table.Column<int>(type: "int", nullable: true),
                    PageId = table.Column<int>(type: "int", nullable: false),
                    CanView = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CanCreate = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CanEdit = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CanDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPagePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPagePermissions_Pages_PageId",
                        column: x => x.PageId,
                        principalTable: "Pages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPagePermissions_UserTypes_UserTypeId",
                        column: x => x.UserTypeId,
                        principalTable: "UserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPagePermissions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ServerId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblAccounts_tblApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "tblApplications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblAccounts_tblServers_ServerId",
                        column: x => x.ServerId,
                        principalTable: "tblServers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblDomains",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DomainName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ServerId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDomains", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblDomains_tblApplications",
                        column: x => x.ApplicationId,
                        principalTable: "tblApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblDomains_tblServers",
                        column: x => x.ServerId,
                        principalTable: "tblServers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblDBObjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ObjectTypeId = table.Column<int>(type: "int", nullable: false),
                    Schema = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DatabaseId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    LastUpdatedUser = table.Column<int>(type: "int", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDBObjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblDBObjects_tblApplications",
                        column: x => x.ApplicationId,
                        principalTable: "tblApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblDBObjects_tblDBObjectTypes",
                        column: x => x.ObjectTypeId,
                        principalTable: "tblDBObjectTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblDBObjects_tblDatabases",
                        column: x => x.DatabaseId,
                        principalTable: "tblDatabases",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfigurationSettingName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    SenderEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    SMTP_Server = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    SMTP_Port = table.Column<int>(type: "int", nullable: false),
                    ToEmailId = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CCEmailId = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    TargetStartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfigurationSettings_tblAccounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "tblAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConfigurationSettings_tblApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "tblApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmailConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmailId = table.Column<int>(type: "int", nullable: false),
                    ConfigurationId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfigName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailConfigurations_ConfigurationSettings_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "ConfigurationSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmailConfigurations_EmailSettings_EmailId",
                        column: x => x.EmailId,
                        principalTable: "EmailSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationSettings_AccountId",
                table: "ConfigurationSettings",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationSettings_ApplicationId",
                table: "ConfigurationSettings",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailConfiguration_Email_Config_Unique",
                table: "EmailConfigurations",
                columns: new[] { "EmailId", "ConfigurationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailConfigurations_ConfigurationId",
                table: "EmailConfigurations",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailSettings_EmailName_Unique",
                table: "EmailSettings",
                column: "EmailName",
                unique: true,
                filter: "[EmailName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Pages_ParentPageId",
                table: "Pages",
                column: "ParentPageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblAccounts_ApplicationId",
                table: "tblAccounts",
                column: "ApplicationId",
                unique: true,
                filter: "([ApplicationId] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_tblAccounts_ServerId",
                table: "tblAccounts",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblApplications_AppType",
                table: "tblApplications",
                column: "AppType");

            migrationBuilder.CreateIndex(
                name: "IX_tblApplications_DomainId",
                table: "tblApplications",
                column: "DomainId");

            migrationBuilder.CreateIndex(
                name: "IX_tblApplications_ServerId",
                table: "tblApplications",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDatabases_ServerId",
                table: "tblDatabases",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDBObjects_ApplicationId",
                table: "tblDBObjects",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDBObjects_DatabaseId",
                table: "tblDBObjects",
                column: "DatabaseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDBObjects_ObjectTypeId",
                table: "tblDBObjects",
                column: "ObjectTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDomains_ApplicationId",
                table: "tblDomains",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDomains_ServerId",
                table: "tblDomains",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_DomainId",
                table: "tblServers",
                column: "DomainId");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_OSVersion",
                table: "tblServers",
                column: "OSVersion");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_Owner",
                table: "tblServers",
                column: "Owner");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_ServerEnv",
                table: "tblServers",
                column: "ServerEnv");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_ServerOS",
                table: "tblServers",
                column: "ServerOS");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_ServerType",
                table: "tblServers",
                column: "ServerType");

            migrationBuilder.CreateIndex(
                name: "IX_tblServers_Zone",
                table: "tblServers",
                column: "Zone");

            migrationBuilder.CreateIndex(
                name: "IX_UserPagePermissions_PageId",
                table: "UserPagePermissions",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPagePermissions_Unique",
                table: "UserPagePermissions",
                columns: new[] { "UserId", "UserTypeId", "PageId" },
                unique: true,
                filter: "[UserId] IS NOT NULL AND [UserTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserPagePermissions_UserTypeId",
                table: "UserPagePermissions",
                column: "UserTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TypeID",
                table: "Users",
                column: "TypeID");


            // Seed UserTypes table
            migrationBuilder.InsertData(
                table: "UserTypes",
                columns: new[] { "Id", "TypeName", "Description", "IsActive", "CreatedDate", "CreatedBy", "LastUpdatedDate", "LastUpdatedBy" },
                values: new object?[] { 1, "Super Admin", "test", true, new DateTime(2025, 8, 4, 14, 17, 43, 360, DateTimeKind.Utc).AddTicks(0), null, null, null }
            );

            // Seed Users table
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "UserName", "Password", "EmployeeName", "TypeID", "Valid", "UseActiveDirectoryAuth", "TokenExpiryMinutes", "CanAccessDev", "CanAccessProd", "CreatedDate", "CreatedBy", "LastUpdatedDate", "LastUpdatedBy" },
                values: new object?[] { 3, "410072", "123456", "Ashfaque Chaudhary", 1, true, true, 60, true, true, new DateTime(2025, 8, 4, 14, 17, 46, 620, DateTimeKind.Utc).AddTicks(0), null, null, null }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailConfigurations");

            migrationBuilder.DropTable(
                name: "tblDBObjects");

            migrationBuilder.DropTable(
                name: "tblDomains");

            migrationBuilder.DropTable(
                name: "UserPagePermissions");

            migrationBuilder.DropTable(
                name: "ConfigurationSettings");

            migrationBuilder.DropTable(
                name: "EmailSettings");

            migrationBuilder.DropTable(
                name: "tblDBObjectTypes");

            migrationBuilder.DropTable(
                name: "tblDatabases");

            migrationBuilder.DropTable(
                name: "Pages");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "tblAccounts");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.DropTable(
                name: "tblApplications");

            migrationBuilder.DropTable(
                name: "tblApplicationType");

            migrationBuilder.DropTable(
                name: "tblServers");

            migrationBuilder.DropTable(
                name: "tblServerEnv");

            migrationBuilder.DropTable(
                name: "tblServerOS");

            migrationBuilder.DropTable(
                name: "tblServerOSVersion");

            migrationBuilder.DropTable(
                name: "tblServerOwner");

            migrationBuilder.DropTable(
                name: "tblServerType");

            migrationBuilder.DropTable(
                name: "tblServerZone");
        }
    }
}

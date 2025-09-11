using ServiceCatalogue.Api.Middleware;
using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Services;
using ServiceCatalogue.Business.Services.AccountServices;
using ServiceCatalogue.Business.Services.ApiEndpointServices;
using ServiceCatalogue.Business.Services.ApplicationServices;
using ServiceCatalogue.Business.Services.ApplicationTypeServices;
using ServiceCatalogue.Business.Services.DashboardServices;
using ServiceCatalogue.Business.Services.DashBoardServices;
using ServiceCatalogue.Business.Services.DataBaseServices;
using ServiceCatalogue.Business.Services.DBObjectServices;
using ServiceCatalogue.Business.Services.DBObjectTypeServices;
using ServiceCatalogue.Business.Services.DomainServices;
using ServiceCatalogue.Business.Services.IAuthServices;
using ServiceCatalogue.Business.Services.PageServices;
using ServiceCatalogue.Business.Services.ServerEnvServices;
using ServiceCatalogue.Business.Services.ServerOsServices;
using ServiceCatalogue.Business.Services.ServerOsVerServices;
using ServiceCatalogue.Business.Services.ServerOwnerServices;
using ServiceCatalogue.Business.Services.ServersServices;
using ServiceCatalogue.Business.Services.ServerTypeServices;
using ServiceCatalogue.Business.Services.ServerZoneServices;
using ServiceCatalogue.Business.Services.UserPagePermissionServices;
using ServiceCatalogue.Business.Services.UserServices;
using ServiceCatalogue.Business.Services.UserTypeServices;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository;
using ServiceCatalogue.DataAccess.Repository.AccountRepo;
using ServiceCatalogue.DataAccess.Repository.ApiEndpointRepo;
using ServiceCatalogue.DataAccess.Repository.ApplicationRepo;
using ServiceCatalogue.DataAccess.Repository.ApplicationTypeRepo;
using ServiceCatalogue.DataAccess.Repository.DataBaseRepo;
using ServiceCatalogue.DataAccess.Repository.DBObjectRepo;
using ServiceCatalogue.DataAccess.Repository.DBObjectTypeRepo;
using ServiceCatalogue.DataAccess.Repository.DomainRepo;
using ServiceCatalogue.DataAccess.Repository.ITblServerEnvRepo;
using ServiceCatalogue.DataAccess.Repository.PageRepo;
using ServiceCatalogue.DataAccess.Repository.ServerOsRepo;
using ServiceCatalogue.DataAccess.Repository.ServerOsVerRepo;
using ServiceCatalogue.DataAccess.Repository.ServerOwnerRepo;
using ServiceCatalogue.DataAccess.Repository.ServersRepo;
using ServiceCatalogue.DataAccess.Repository.ServersServices;
using ServiceCatalogue.DataAccess.Repository.ServerTypeRepo;
using ServiceCatalogue.DataAccess.Repository.ServerZoneRepo;
using ServiceCatalogue.DataAccess.Repository.UnitOfWorks;
using ServiceCatalogue.DataAccess.Repository.UserPagePermissionRepo;
using ServiceCatalogue.DataAccess.Repository.UserRepo;
using ServiceCatalogue.DataAccess.Repository.UserTypeRepo;
using ServiceCatalogue.Shared.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DevelopmentConnection")));
#region Services injection 
//����� ��� Repository
builder.Services.AddScoped<IServerRepository, ServerRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<ITblServerEnvRepository, TblServerEnvRepository>();
builder.Services.AddScoped<ITblServerORepository, TblServerORepository>();
builder.Services.AddScoped<IApplicationTypeRepository, ApplicationTypeRepository>();
builder.Services.AddScoped<IServerOsVersionRepository, ServerOsVersionRepository>();
builder.Services.AddScoped<IServerOwnerRepository, ServerOwnerRepository>();
builder.Services.AddScoped<ITblServerTypeRepository, TblServerTypeRepository>();
builder.Services.AddScoped<ITblDatabaseRepository, TblDatabaseRepository>();
builder.Services.AddScoped<IServerZoneRepository, ServerZoneRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDomainRepository, DomainRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IEmailSettingsRepository, EmailSettingsRepository>();
builder.Services.AddScoped<IConfigurationSettingsRepository, ConfigurationSettingsRepository>();
builder.Services.AddScoped<ITblDBObjectRepository, TblDBObjectRepository>();
builder.Services.AddScoped<ITblDBObjectTypeRepository, TblDBObjectTypeRepository>();
builder.Services.AddScoped<IApiEndpointRepository, ApiEndpointRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserTypeRepository, UserTypeRepository>();
builder.Services.AddScoped<IPageRepository, PageRepository>();
builder.Services.AddScoped<IUserPagePermissionRepository, UserPagePermissionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//********************************************************************************
// ����� ��� Service
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<ITblServerOService, TblServerOService>();
builder.Services.AddScoped<IApplicationTypeService, ApplicationTypeService>();
builder.Services.AddScoped<ITblServerEnvService, TblServerEnvService>();
builder.Services.AddScoped<IServerOsVersionService, ServerOsVersionService>();
builder.Services.AddScoped<ITblServerTypeService, TblServerTypeService>();
builder.Services.AddScoped<IServerOwnerService, ServerOwnerService>();
builder.Services.AddScoped<ITblDatabaseService, TblDatabaseService>();
builder.Services.AddScoped<IServerZoneService, ServerZoneService>();
builder.Services.AddScoped<IAuthService, AuthServices>();
builder.Services.AddScoped<IDomainService, DomainService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IEmailSettingsService, EmailSettingsService>();
builder.Services.AddScoped<IConfigurationSettingsService, ConfigurationSettingsService>();
builder.Services.AddScoped<IVServerService, VServerService>();
builder.Services.AddScoped<IDBObjectService, DBObjectService>();
builder.Services.AddScoped<IDBObjectTypeService, DBObjectTypeService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserTypeService, UserTypeService>();
builder.Services.AddScoped<IApiEndpointService, ApiEndpointService>();
builder.Services.AddScoped<IPageService, PageService>();
builder.Services.AddScoped<IUserPagePermissionService, UserPagePermissionService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<ISessionService, SessionService>();
//********************************************************************************
#endregion

var jwtSettings = builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
if (jwtSettings == null)
{
    throw new InvalidOperationException("JwtSettings section is missing in appsettings.json");
}
// ����� CORS �� API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("https://localhost:7034")  // ����� URL ������� �������� ���
              .AllowAnyMethod()
              .AllowAnyHeader();

    });
});
// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        //options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true; // ��� ������ ����� JSON
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(o =>
{
    o.RequireHttpsMetadata = false;
    o.SaveToken = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {

        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
    };
});

//Cache for middleware
builder.Services.AddMemoryCache();

var app = builder.Build();

// Warmup cache on startup
using (var scope = app.Services.CreateScope())
{
    var cacheService = scope.ServiceProvider.GetService<IPageCacheService>();
    if (cacheService != null)
    {
        await cacheService.WarmupCacheAsync();
    }
}
//for new dev db
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // only applies migrations to existing DB
}
//for new dev db

// ����� CORS �� ��� API
app.UseCors("AllowAll");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseMiddleware<ApiPermissionMiddleware>();
app.UseAuthorization();

// Add global exception handling middleware
app.UseMiddleware<ServiceCatalogue.Api.Middleware.GlobalExceptionHandlingMiddleware>();

app.MapControllers();
app.Run();

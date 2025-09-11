using ServiceCatalogue.Web.Services;

namespace ServiceCatalogue.Web.Startup
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            services.AddScoped<AuthService>();
            services.AddScoped<ServersService>();
            services.AddScoped<OSNameService>();
            services.AddScoped<OSVersionsService>();
            services.AddScoped<ServerTypesService>();
            services.AddScoped<ServerEnvTypesService>();
            services.AddScoped<ServerOwnerService>();
            services.AddScoped<ServerZoneService>();
            services.AddScoped<AppTypesService>();
            services.AddScoped<ApplicationsService>();
            services.AddScoped<DatabaseService>();
            services.AddScoped<DomainsService>();
            services.AddScoped<AccountsService>();
            services.AddScoped<DashboardService>();
            services.AddScoped<ConfigurationService>();
            services.AddScoped<EmailSettingService>();
            services.AddScoped<DBObjectsService>();
            services.AddScoped<DBObjectTypesService>();
            services.AddScoped<ApiEndpointsService>();
            services.AddScoped<UsersService>();
            services.AddScoped<UserTypesService>();
            services.AddScoped<PageService>();

            // Register PermissionService with ApiService dependency (not HttpClient)
            services.AddScoped<IPermissionService, PermissionService>();

            return services;
        }
    }
}

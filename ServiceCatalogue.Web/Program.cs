using ServiceCatalogue.Web.Helpers;
using ServiceCatalogue.Web.Services;
using ServiceCatalogue.Web.Startup;

var builder = WebApplication.CreateBuilder(args);

// Read API settings from the configuration file
var baseAddress = builder.Configuration["ApiSettings:BaseUrl"];
builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri(baseAddress);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN"; // Ensure this matches the header you're sending
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddAppServices();
builder.Services.AddControllers(); // Enable API controllers

// Add services to the dependency injection container
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure CORS settings to allow access from any origin
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Check the environment and enable error handling if not in development mode
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

Console.WriteLine("======= APPLICATION: Starting up - Middleware will be registered next =======");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

// Enable routing system FIRST
app.UseRouting();

Console.WriteLine("======= APPLICATION: About to register AuthenticationMiddleware AFTER UseRouting =======");
// FIXED: Move middleware AFTER UseRouting so route values are populated
app.UseMiddleware<AuthenticationMiddleware>();
Console.WriteLine("======= APPLICATION: AuthenticationMiddleware registered successfully =======");

// Apply CORS policy allowing all requests
app.UseCors("AllowAll");

// Enable authentication and authorization system
app.UseAuthorization();

// Define the default route mapping
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

Console.WriteLine("======= APPLICATION: All middleware registered, starting application =======");

// Run the application
app.Run();


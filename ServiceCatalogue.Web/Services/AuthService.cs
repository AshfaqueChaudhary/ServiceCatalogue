using ServiceCatalogue.Web.Helpers;
using ServiceCatalogue.Web.Models.Dtos.Auth;
using System.Text;

namespace ServiceCatalogue.Web.Services
{
    public class AuthService
    {
        private readonly ApiService _apiService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(ApiService apiService, IHttpContextAccessor httpContextAccessor)
        {
            _apiService = apiService;
            _httpContextAccessor = httpContextAccessor;
        }

        //Working uncomment later
        //public async Task<(bool Success, string Message)> Login(LoginRequestDto model)
        //{
        //    try
        //    {
        //        // First check if user exists in the database via API
        //        HttpResponseMessage httpResponse = null;

        //        try
        //        {
        //            // Get the raw HTTP response instead of directly deserializing
        //            httpResponse = await _apiService.PostAsyncWithFullResponse("api/Auth/Login", model);

        //            // Check for specific status codes
        //            if (httpResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
        //            {
        //                // Handle 400 Bad Request specifically
        //                string errorContent = await httpResponse.Content.ReadAsStringAsync();
        //                return (false, $"App Access Denied or check your username and password.");
        //            }
        //            else if (!httpResponse.IsSuccessStatusCode)
        //            {
        //                return (false, $"API error: {httpResponse.StatusCode}");
        //            }

        //            // If success, deserialize the content into AuthModelDto
        //            var authResponse = await httpResponse.Content.ReadFromJsonAsync<AuthModelDto>();

        //            // If authentication failed
        //            if (authResponse == null || !authResponse.IsAuthenticated || string.IsNullOrEmpty(authResponse.Token))
        //            {
        //                return (false, authResponse?.Message ?? "Authentication failed");
        //            }

        //            // User exists in database, now try Active Directory authentication
        //            try
        //            {
        //                var config = new ConfigurationBuilder()
        //                    .SetBasePath(Directory.GetCurrentDirectory())
        //                    .AddJsonFile("appsettings.json")
        //                    .Build();

        //                var ldapPath = config["ActiveDirectory:LdapPath"];
        //                var serviceAccountUsername = config["ActiveDirectory:ServiceAccountName"];
        //                var serviceAccountPassword = config["ActiveDirectory:ServiceAccountPassword"];

        //                if (string.IsNullOrEmpty(ldapPath) ||
        //                    string.IsNullOrEmpty(serviceAccountUsername) ||
        //                    string.IsNullOrEmpty(serviceAccountPassword))
        //                {
        //                    return (false, "Active Directory configuration is missing.");
        //                }

        //                bool isAdAuthenticated = ActiveDirectoryHelper.AuthenticateUser(
        //                    model.UserName,
        //                    model.Password,
        //                    ldapPath,
        //                    serviceAccountUsername,
        //                    serviceAccountPassword);

        //                if (!isAdAuthenticated)
        //                {
        //                    return (false, "Active Directory authentication failed. Please check your credentials.");
        //                }

        //                // Both database check and AD authentication succeeded
        //                var session = _httpContextAccessor.HttpContext?.Session;
        //                if (session != null)
        //                {
        //                    session.SetString("UserName", authResponse.UserName ?? model.UserName);
        //                    session.SetString("EmployeeName", authResponse.EmployeeName ?? model.UserName);
        //                    session.SetString("UserRole", authResponse.TypeID?.ToString() ?? "1");
        //                    session.SetString("UserID", authResponse.UserID.ToString());
        //                    //session.SetInt32("UserID", authResponse.UserID);
        //                    session.SetString("IsAuthenticated", "true");
        //                    session.SetString("AuthSource", "ActiveDirectory");

        //                    // Store JWT token and expiry
        //                    session.SetString("Token", authResponse.Token);
        //                    session.SetString("TokenExpiry", authResponse.ExpiresOn.ToString("o"));
        //                }

        //                return (true, "Login successful");
        //            }
        //            catch (Exception ex)
        //            {
        //                return (false, $"Active Directory authentication error: {ex.Message}");
        //            }
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            return (false, $"Cannot connect to authentication service. Please try again later.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return (false, $"Error: Try with correct Username and Password");
        //    }
        //}

        //Skipping AD authentication based on UseActiveDirectoryAuth flag
        public async Task<(bool Success, string Message)> Login(LoginRequestDto model)
        {
            try
            {
                // First check if user exists in the database via API
                HttpResponseMessage httpResponse = null;

                try
                {
                    // Get the raw HTTP response instead of directly deserializing
                    httpResponse = await _apiService.PostAsyncWithFullResponse("api/Auth/Login", model);

                    // Check for specific status codes
                    if (httpResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        // Handle 400 Bad Request specifically
                        string errorContent = await httpResponse.Content.ReadAsStringAsync();
                        return (false, $"App Access Denied or check your username and password.");
                    }
                    else if (!httpResponse.IsSuccessStatusCode)
                    {
                        return (false, $"API error: {httpResponse.StatusCode}");
                    }

                    // If success, deserialize the content into AuthModelDto
                    var authResponse = await httpResponse.Content.ReadFromJsonAsync<AuthModelDto>();

                    // If authentication failed
                    if (authResponse == null || !authResponse.IsAuthenticated || string.IsNullOrEmpty(authResponse.Token))
                    {
                        return (false, authResponse?.Message ?? "Authentication failed");
                    }

                    // Check if user requires Active Directory authentication by parsing the token
                    bool useActiveDirectoryAuth = false;
                    try
                    {
                        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                        var jsonToken = handler.ReadJwtToken(authResponse.Token);
                        var useAdClaim = jsonToken.Claims.FirstOrDefault(x => x.Type == "UseActiveDirectoryAuth");
                        if (useAdClaim != null && bool.TryParse(useAdClaim.Value, out useActiveDirectoryAuth))
                        {
                            // Successfully parsed the UseActiveDirectoryAuth claim
                        }
                    }
                    catch
                    {
                        // If token parsing fails, default to false
                        useActiveDirectoryAuth = false;
                    }

                    // If user doesn't require AD authentication, login directly
                    if (!useActiveDirectoryAuth)
                    {
                        // Set session data for the user (database authentication only)
                        var session = _httpContextAccessor.HttpContext?.Session;
                        if (session != null)
                        {
                            session.SetString("UserName", authResponse.UserName ?? model.UserName);
                            session.SetString("EmployeeName", authResponse.EmployeeName ?? model.UserName);
                            session.SetString("UserRole", authResponse.TypeID?.ToString() ?? "3");
                            session.SetString("UserID", authResponse.UserID.ToString());
                            session.SetString("IsAuthenticated", "true");
                            session.SetString("AuthSource", "Database");

                            // Store JWT token and expiry
                            session.SetString("Token", authResponse.Token);
                            session.SetString("TokenExpiry", authResponse.ExpiresOn.ToString("o"));
                        }

                        return (true, "Login successful (database authentication)");
                    }

                    // User requires AD authentication, proceed with Active Directory validation
                    try
                    {
                        var config = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json")
                            .Build();

                        var ldapPath = config["ActiveDirectory:LdapPath"];
                        var serviceAccountUsername = config["ActiveDirectory:ServiceAccountName"];
                        var serviceAccountPassword = config["ActiveDirectory:ServiceAccountPassword"];

                        if (string.IsNullOrEmpty(ldapPath) ||
                            string.IsNullOrEmpty(serviceAccountUsername) ||
                            string.IsNullOrEmpty(serviceAccountPassword))
                        {
                            return (false, "Active Directory configuration is missing.");
                        }

                        bool isAdAuthenticated = ActiveDirectoryHelper.AuthenticateUser(
                            model.UserName,
                            model.Password,
                            ldapPath,
                            serviceAccountUsername,
                            serviceAccountPassword);

                        if (!isAdAuthenticated)
                        {
                            return (false, "Active Directory authentication failed. Please check your credentials.");
                        }

                        // Both database check and AD authentication succeeded
                        var session = _httpContextAccessor.HttpContext?.Session;
                        if (session != null)
                        {
                            session.SetString("UserName", authResponse.UserName ?? model.UserName);
                            session.SetString("EmployeeName", authResponse.EmployeeName ?? model.UserName);
                            session.SetString("UserRole", authResponse.TypeID?.ToString() ?? "1");
                            session.SetString("UserTypeName", authResponse.UserTypeName ?? "Admin");
                            session.SetString("UserID", authResponse.UserID.ToString());
                            session.SetString("IsAuthenticated", "true");
                            session.SetString("AuthSource", "ActiveDirectory");

                            // Store JWT token and expiry
                            session.SetString("Token", authResponse.Token);
                            session.SetString("TokenExpiry", authResponse.ExpiresOn.ToString("o"));
                        }

                        return (true, "Login successful (Active Directory authentication)");
                    }
                    catch (Exception ex)
                    {
                        return (false, $"Active Directory authentication error: {ex.Message}");
                    }
                }
                catch (HttpRequestException ex)
                {
                    return (false, $"Cannot connect to authentication service. Please try again later.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: Try with correct Username and Password");
            }
        }


        public void Logout()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.Clear();

                // Set a flag indicating the user has explicitly logged out
                session.SetString("LoggedOut", "true");

                // Clear authentication cookies if you're using any
                if (_httpContextAccessor.HttpContext != null)
                {
                    foreach (var cookie in _httpContextAccessor.HttpContext.Request.Cookies.Keys)
                    {
                        _httpContextAccessor.HttpContext.Response.Cookies.Delete(cookie);
                    }
                }
            }
        }

        public bool IsAuthenticated()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session?.GetString("IsAuthenticated") != "true")
            {
                return false;
            }

            // Check token expiration
            string tokenExpiryStr = session.GetString("TokenExpiry");
            if (string.IsNullOrEmpty(tokenExpiryStr))
            {
                return false;
            }

            if (DateTime.TryParse(tokenExpiryStr, out DateTime tokenExpiry))
            {
                // Add a small buffer (e.g., 1 minute) to ensure we don't use tokens that are about to expire
                if (tokenExpiry <= DateTime.UtcNow.AddMinutes(1))
                {
                    // Token is expired or about to expire, log the user out
                    Logout();
                    return false;
                }
            }
            else
            {
                // If we can't parse the expiry date, log the user out
                Logout();
                return false;
            }

            return true;
        }

        public string GetCurrentUserName()
        {
            if (!IsAuthenticated())
            {
                return "Guest";
            }
            return _httpContextAccessor.HttpContext?.Session.GetString("EmployeeName") ?? "Guest";
        }

        public string GetCurrentUserRole()
        {
            if (!IsAuthenticated())
            {
                return "";
            }
            return _httpContextAccessor.HttpContext?.Session.GetString("UserRole") ?? "";
        }

        public string GetAuthToken()
        {
            if (!IsAuthenticated())
            {
                return null;
            }
            return _httpContextAccessor.HttpContext?.Session.GetString("Token");
        }

        public TimeSpan? GetTokenTimeRemaining()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            string tokenExpiryStr = session?.GetString("TokenExpiry");

            if (string.IsNullOrEmpty(tokenExpiryStr))
            {
                return null;
            }

            if (DateTime.TryParse(tokenExpiryStr, out DateTime tokenExpiry))
            {
                var timeRemaining = tokenExpiry - DateTime.UtcNow;
                return timeRemaining.TotalSeconds > 0 ? timeRemaining : TimeSpan.Zero;
            }

            return null;
        }
    }
}

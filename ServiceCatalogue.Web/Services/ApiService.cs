//using System.Text.Json;

//namespace ServiceCatalogue.Web.Services
//{
//    public class ApiService
//    {
//        private readonly HttpClient _httpClient;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public ApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
//        {
//            _httpClient = httpClient;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        private void AddAuthorizationHeader()
//        {
//            // var token = _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == "AccessToken")?.Value;
//            // if (!string.IsNullOrEmpty(token))
//            // {
//            //     _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
//            // }

//            var authService = _httpContextAccessor.HttpContext?.RequestServices.GetService<AuthService>();
//            if (authService != null)
//            {
//                var token = authService.GetAuthToken();
//                if (!string.IsNullOrEmpty(token))
//                {
//                    _httpClient.DefaultRequestHeaders.Authorization =
//                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
//                }
//            }
//        }

//        //public async Task<T> GetAsync<T>(string uri, bool requireAuth = false)
//        //{
//        //    if (requireAuth)
//        //    {
//        //        AddAuthorizationHeader();
//        //    }

//        //    var response = await _httpClient.GetAsync(uri);

//        //    //if (response.StatusCode == HttpStatusCode.Unauthorized)
//        //    //{
//        //    //    // Handle unauthorized response
//        //    //    await _httpContextAccessor.HttpContext.SignOutAsync(Constrants.AuthScheme);
//        //    //    return default;
//        //    //}

//        //    response.EnsureSuccessStatusCode();
//        //    return await response.Content.ReadFromJsonAsync<T>();
//        //}
//        public async Task<T> GetAsync<T>(string uri, bool requireAuth = true)
//        {
//            //if (requireAuth)
//            //{
//            //    AddAuthorizationHeader();
//            //}

//            // forl logout
//            if (requireAuth)
//            {
//                AddAuthorizationHeader();

//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }
//            var response = await _httpClient.GetAsync(uri);
//            response.EnsureSuccessStatusCode();
//            return await response.Content.ReadFromJsonAsync<T>();
//            //return JsonConvert.DeserializeObject<T>(content);
//        }


//        public async Task<T> GetByIdAsync<T>(string uri, bool requireAuth = true)
//        {
//            //if (requireAuth)
//            //{
//            //    AddAuthorizationHeader();
//            //}

//            // forl logout
//            if (requireAuth)
//            {
//                AddAuthorizationHeader();

//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }
//            var response = await _httpClient.GetAsync(uri);
//            response.EnsureSuccessStatusCode();
//            return await response.Content.ReadFromJsonAsync<T>();
//        }

//        public async Task<TResponse> InsertAsync<TRequest, TResponse>(string uri, TRequest data, bool requireAuth = true)
//        {
//            //for logout 
//            if (requireAuth)
//            {
//                AddAuthorizationHeader();

//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }
//            //with response
//            var response = await _httpClient.PostAsJsonAsync(uri, data);
//            if (response.IsSuccessStatusCode)
//            {
//                return await response.Content.ReadFromJsonAsync<TResponse>();
//            }
//            else
//            {
//                var errorContent = await response.Content.ReadAsStringAsync();
//                //return JsonConvert.DeserializeObject<TResponse>(errorContent);
//                throw new Exception(errorContent);
//            }
//        }

//        public async Task UpdateAsync<TRequest>(string uri, TRequest data, bool requireAuth = true)
//        {
//            // forl logout
//            if (requireAuth)
//            {
//                AddAuthorizationHeader();

//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }

//            var response = await _httpClient.PutAsJsonAsync(uri, data);
//            //response.EnsureSuccessStatusCode();
//            if (!response.IsSuccessStatusCode)
//            {
//                var errorContent = await response.Content.ReadAsStringAsync();
//                throw new Exception(errorContent); // Pass the API error content up
//            }
//        }

//        public async Task DeleteAsync(string uri, bool requireAuth = true)
//        {

//            if (requireAuth)
//            {
//                AddAuthorizationHeader();

//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }

//            var response = await _httpClient.DeleteAsync(uri);
//            //response.EnsureSuccessStatusCode();
//            if (!response.IsSuccessStatusCode)
//            {
//                var errorContent = await response.Content.ReadAsStringAsync();
//                throw new Exception(errorContent); // Pass the API error content up
//            }
//        }

//        public async Task<HttpResponseMessage> DeleteaAsync(string uri, bool requireAuth = true)
//        {
//            if (requireAuth)
//            {
//                AddAuthorizationHeader();
//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }

//            // إرجاع الـ response مباشرة بدون EnsureSuccessStatusCode
//            return await _httpClient.DeleteAsync(uri);
//        }

//        public async Task<HttpResponseMessage> PostAsyncWithFullResponse(string uri, object data, bool requireAuth = false)
//        {
//            if (requireAuth)
//            {
//                AddAuthorizationHeader();

//                if (!IsAuthenticated())
//                {
//                    throw new UnauthorizedAccessException("User is not authenticated");
//                }
//            }

//            return await _httpClient.PostAsJsonAsync(uri, data);
//        }

//        private bool IsAuthenticated()
//        {
//            //return _httpContextAccessor.HttpContext?.Session.GetString("IsAuthenticated") == "true";

//            var authService = _httpContextAccessor.HttpContext?.RequestServices.GetService<AuthService>();
//            return authService != null && authService.IsAuthenticated();
//        }

//        // Add this method if it doesn't exist
//        public async Task<IEnumerable<T>> GetSearchWithStructuredResponseAsync<T>(string uri, bool requireAuth = true)
//        {
//            try
//            {
//                if (requireAuth)
//                {
//                    AddAuthorizationHeader();

//                    if (!IsAuthenticated())
//                    {
//                        throw new UnauthorizedAccessException("User is not authenticated");
//                    }
//                }

//                var response = await _httpClient.GetAsync(uri);
//                response.EnsureSuccessStatusCode();

//                var content = await response.Content.ReadAsStringAsync();
//                Console.WriteLine($"GetSearchWithStructuredResponseAsync - Response: {content}");

//                if (string.IsNullOrWhiteSpace(content))
//                {
//                    return new List<T>();
//                }

//                var jsonOptions = new JsonSerializerOptions
//                {
//                    PropertyNameCaseInsensitive = true,
//                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
//                };

//                // Try to parse as structured response first
//                try
//                {
//                    using var document = JsonDocument.Parse(content);
//                    var root = document.RootElement;

//                    if (root.TryGetProperty("isSuccess", out var isSuccessElement) &&
//                        root.TryGetProperty("data", out var dataElement))
//                    {
//                        var isSuccess = isSuccessElement.GetBoolean();
//                        if (!isSuccess)
//                        {
//                            Console.WriteLine("API returned failure response");
//                            return new List<T>();
//                        }

//                        var dataJson = dataElement.GetRawText();
//                        return JsonSerializer.Deserialize<IEnumerable<T>>(dataJson, jsonOptions) ?? new List<T>();
//                    }
//                }
//                catch (JsonException ex)
//                {
//                    Console.WriteLine($"Failed to parse structured response: {ex.Message}");
//                }

//                // Fallback to direct deserialization
//                return JsonSerializer.Deserialize<IEnumerable<T>>(content, jsonOptions) ?? new List<T>();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"GetSearchWithStructuredResponseAsync error: {ex.Message}");
//                throw;
//            }
//        }
//    }

//}

using System.Text.Json;

namespace ServiceCatalogue.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApiService> _logger;

        public ApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // Add user information headers for API permission middleware
        private void AddUserHeaders(HttpRequestMessage request)
        {
            try
            {
                var context = _httpContextAccessor.HttpContext;
                if (context?.Session != null)
                {
                    var userId = context.Session.GetString("UserID");
                    var userTypeId = context.Session.GetString("UserRole");

                    if (!string.IsNullOrEmpty(userId))
                    {
                        request.Headers.Add("X-User-Id", userId);
                        _logger.LogDebug("Added X-User-Id header: {UserId}", userId);
                    }

                    if (!string.IsNullOrEmpty(userTypeId))
                    {
                        request.Headers.Add("X-User-Type", userTypeId);
                        _logger.LogDebug("Added X-User-Type header: {UserTypeId}", userTypeId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding user headers to API request");
            }
        }

        private void AddAuthorizationHeader()
        {
            var authService = _httpContextAccessor.HttpContext?.RequestServices.GetService<AuthService>();
            if (authService != null)
            {
                var token = authService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
            }
        }

        public async Task<T> GetAsync<T>(string uri, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var request = new HttpRequestMessage(HttpMethod.Get, uri);
                AddUserHeaders(request); // Add user headers for permission checking

                var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Access denied - insufficient permissions");
                }

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, GetJsonOptions());
            }
            catch (UnauthorizedAccessException)
            {
                throw; // Re-throw authorization exceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAsync for URI: {Uri}", uri);
                throw;
            }
        }

        public async Task<T> GetByIdAsync<T>(string uri, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var request = new HttpRequestMessage(HttpMethod.Get, uri);
                AddUserHeaders(request);

                var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Access denied - insufficient permissions");
                }

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, GetJsonOptions());
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetByIdAsync for URI: {Uri}", uri);
                throw;
            }
        }

        public async Task<TResponse> InsertAsync<TRequest, TResponse>(string uri, TRequest data, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var json = JsonSerializer.Serialize(data, GetJsonOptions());
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, uri)
                {
                    Content = content
                };
                AddUserHeaders(request);

                var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Access denied - insufficient permissions to create");
                }

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TResponse>(responseContent, GetJsonOptions());
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"API Error ({response.StatusCode}): {errorContent}");
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in InsertAsync for URI: {Uri}", uri);
                throw;
            }
        }

        public async Task UpdateAsync<TRequest>(string uri, TRequest data, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var json = JsonSerializer.Serialize(data, GetJsonOptions());
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Put, uri)
                {
                    Content = content
                };
                AddUserHeaders(request);

                var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Access denied - insufficient permissions to edit");
                }

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"API Error ({response.StatusCode}): {errorContent}");
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateAsync for URI: {Uri}", uri);
                throw;
            }
        }

        public async Task DeleteAsync(string uri, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var request = new HttpRequestMessage(HttpMethod.Delete, uri);
                AddUserHeaders(request);

                var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Access denied - insufficient permissions to delete");
                }

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"API Error ({response.StatusCode}): {errorContent}");
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteAsync for URI: {Uri}", uri);
                throw;
            }
        }

        public async Task<HttpResponseMessage> DeleteaAsync(string uri, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();
                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var request = new HttpRequestMessage(HttpMethod.Delete, uri);
                AddUserHeaders(request);

                return await _httpClient.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteaAsync for URI: {Uri}", uri);
                throw;
            }
        }

        public async Task<HttpResponseMessage> PostAsyncWithFullResponse(string uri, object data, bool requireAuth = false)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var json = JsonSerializer.Serialize(data, GetJsonOptions());
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, uri)
                {
                    Content = content
                };
                AddUserHeaders(request);

                return await _httpClient.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PostAsyncWithFullResponse for URI: {Uri}", uri);
                throw;
            }
        }

        private bool IsAuthenticated()
        {
            var authService = _httpContextAccessor.HttpContext?.RequestServices.GetService<AuthService>();
            return authService != null && authService.IsAuthenticated();
        }

        public async Task<IEnumerable<T>> GetSearchWithStructuredResponseAsync<T>(string uri, bool requireAuth = true)
        {
            try
            {
                if (requireAuth)
                {
                    AddAuthorizationHeader();

                    if (!IsAuthenticated())
                    {
                        throw new UnauthorizedAccessException("User is not authenticated");
                    }
                }

                var request = new HttpRequestMessage(HttpMethod.Get, uri);
                AddUserHeaders(request);

                var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Access denied - insufficient permissions to search");
                }

                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("GetSearchWithStructuredResponseAsync - Response: {Content}", content);

                if (string.IsNullOrWhiteSpace(content))
                {
                    return new List<T>();
                }

                var jsonOptions = GetJsonOptions();

                // Try to parse as structured response first
                try
                {
                    using var document = JsonDocument.Parse(content);
                    var root = document.RootElement;

                    if (root.TryGetProperty("success", out var successElement) &&
                        root.TryGetProperty("data", out var dataElement))
                    {
                        var isSuccess = successElement.GetBoolean();
                        if (!isSuccess)
                        {
                            _logger.LogWarning("API returned failure response for search");
                            return new List<T>();
                        }

                        var dataJson = dataElement.GetRawText();
                        return JsonSerializer.Deserialize<IEnumerable<T>>(dataJson, jsonOptions) ?? new List<T>();
                    }

                    // Also check for "isSuccess" pattern
                    if (root.TryGetProperty("isSuccess", out var isSuccessElement) &&
                        root.TryGetProperty("data", out var dataElement2))
                    {
                        var isSuccess = isSuccessElement.GetBoolean();
                        if (!isSuccess)
                        {
                            _logger.LogWarning("API returned failure response for search");
                            return new List<T>();
                        }

                        var dataJson = dataElement2.GetRawText();
                        return JsonSerializer.Deserialize<IEnumerable<T>>(dataJson, jsonOptions) ?? new List<T>();
                    }
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Failed to parse structured response, trying direct deserialization");
                }

                // Fallback to direct deserialization
                return JsonSerializer.Deserialize<IEnumerable<T>>(content, jsonOptions) ?? new List<T>();
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSearchWithStructuredResponseAsync error for URI: {Uri}", uri);
                throw;
            }
        }

        private JsonSerializerOptions GetJsonOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }
    }
}


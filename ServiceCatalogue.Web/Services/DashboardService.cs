using ServiceCatalogue.Business.Dtos.DashBoardDtos;
using Newtonsoft.Json;

namespace ServiceCatalogue.Web.Services
{
    public class DashboardService
    {
        private readonly ApiService _apiService;

        public DashboardService(ApiService apiService)
        {
            _apiService = apiService;
        }

        /// <summary>
        /// Gets the dashboard overview data including counts of various entities
        /// </summary>
        public async Task<DashboardDto> GetDashboardDataAsync()
        {
            return await _apiService.GetAsync<DashboardDto>("api/Dashboard");
        }

        /// <summary>
        /// Search dashboard data by various criteria
        /// </summary>
        public async Task<List<DashboardViewModel>> SearchDashboardAsync(
            List<string> serverNames = null,
            List<string> serverIPs = null,
            List<string> domainNames = null,
            List<string> applicationNames = null,
            List<int> applicationTypeIds = null,
            List<string> accountNames = null,
            List<string> serverOwnerNames = null,
            List<string> applicationTypeNames = null,
            List<string> serverOsVersions = null,
            List<string> serverZoneNames = null,
            List<string> databaseNames = null,
            List<string> serverEnvNames = null,
            List<string> serverTypeNames = null,
            string description = null)
        {
            // Build query string parameters
            var queryParams = new List<string>();

            AddQueryParam(queryParams, "serverNames", serverNames);
            AddQueryParam(queryParams, "serverIPs", serverIPs);
            AddQueryParam(queryParams, "domainNames", domainNames);
            AddQueryParam(queryParams, "applicationNames", applicationNames);
            AddQueryParam(queryParams, "applicationTypeIds", applicationTypeIds);
            AddQueryParam(queryParams, "accountNames", accountNames);
            AddQueryParam(queryParams, "serverOwnerNames", serverOwnerNames);
            AddQueryParam(queryParams, "applicationTypeNames", applicationTypeNames);
            AddQueryParam(queryParams, "serverOsVersions", serverOsVersions);
            AddQueryParam(queryParams, "serverZoneNames", serverZoneNames);
            AddQueryParam(queryParams, "databaseNames", databaseNames);
            AddQueryParam(queryParams, "serverEnvNames", serverEnvNames);
            AddQueryParam(queryParams, "serverTypeNames", serverTypeNames);

            if (!string.IsNullOrEmpty(description))
            {
                queryParams.Add($"description={Uri.EscapeDataString(description)}");
            }

            // Construct the URL with query parameters
            string url = "api/Dashboard/searchByEverything";
            if (queryParams.Count > 0)
            {
                url += "?" + string.Join("&", queryParams);
            }

            // Make the API call
            var response = await _apiService.GetAsync<dynamic>(url);

            // Parse the response to get the data property which contains the actual results
            if (response != null && response.data != null)
            {
                // Convert to the expected return type
                var result = JsonConvert.DeserializeObject<List<DashboardViewModel>>(
                    response.data.ToString());
                return result;
            }

            return new List<DashboardViewModel>();
        }

        private void AddQueryParam<T>(List<string> queryParams, string paramName, List<T> values)
        {
            if (values != null && values.Count > 0)
            {
                foreach (var value in values)
                {
                    queryParams.Add($"{paramName}={Uri.EscapeDataString(value.ToString())}");
                }
            }
        }
    }
}

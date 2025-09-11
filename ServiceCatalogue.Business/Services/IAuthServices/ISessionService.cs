namespace ServiceCatalogue.Business.Services.IAuthServices
{
    public interface ISessionService
    {
        Task<bool> IsSessionValidAsync(string token);
        Task<DateTime> GetSessionExpiryAsync(string token);
        Task<int> GetRemainingMinutesAsync(string token);
        Task<bool> ExtendSessionAsync(string token);
        Task<string> GenerateSessionWarningMessageAsync(string token);
        Task<bool> ShouldShowWarningAsync(string token);
    }
} 
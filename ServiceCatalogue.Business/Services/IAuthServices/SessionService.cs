using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using ServiceCatalogue.DataAccess.Repository.UserRepo;

namespace ServiceCatalogue.Business.Services.IAuthServices
{
    public class SessionService : ISessionService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public SessionService(IConfiguration configuration, IUserRepository userRepository)
        {
            _configuration = configuration;
            _userRepository = userRepository;
        }

        public async Task<bool> IsSessionValidAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["JWT:Key"]);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["JWT:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<DateTime> GetSessionExpiryAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = false,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false
                };
                
                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                var jwtToken = (JwtSecurityToken)validatedToken;
                return jwtToken.ValidTo;
            }
            catch
            {
                return DateTime.UtcNow;
            }
        }

        public async Task<int> GetRemainingMinutesAsync(string token)
        {
            var expiry = await GetSessionExpiryAsync(token);
            var remaining = expiry - DateTime.UtcNow;
            return Math.Max(0, (int)remaining.TotalMinutes);
        }

        public async Task<bool> ExtendSessionAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = false,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false
                };
                
                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                var jwtToken = (JwtSecurityToken)validatedToken;
                
                // Get user ID from token
                var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                    return false;

                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null || !user.Valid.GetValueOrDefault())
                    return false;

                // Generate new token with extended expiry
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var tokenExpiryMinutes = user.TokenExpiryMinutes > 0 ? user.TokenExpiryMinutes : 60;

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName ?? ""),
                    new Claim(ClaimTypes.GivenName, user.EmployeeName ?? ""),
                    new Claim(ClaimTypes.Role, user.TypeID?.ToString() ?? "3"),
                    new Claim("TokenExpiryMinutes", tokenExpiryMinutes.ToString()),
                    new Claim("UseActiveDirectoryAuth", user.UseActiveDirectoryAuth.ToString()),
                    new Claim("Environment", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development")
                };

                var newToken = new JwtSecurityToken(
                    issuer: _configuration["JWT:Issuer"],
                    audience: _configuration["JWT:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(tokenExpiryMinutes),
                    signingCredentials: creds
                );

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GenerateSessionWarningMessageAsync(string token)
        {
            var remainingMinutes = await GetRemainingMinutesAsync(token);
            return $"Your session will expire in {remainingMinutes} minutes. Please save your work and continue your session.";
        }

        public async Task<bool> ShouldShowWarningAsync(string token)
        {
            var remainingMinutes = await GetRemainingMinutesAsync(token);
            // Show warning when 5 minutes or less remain
            return remainingMinutes <= 5 && remainingMinutes > 0;
        }
    }
} 
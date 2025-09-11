using ServiceCatalogue.Business.Dtos.LoginDtos;
using ServiceCatalogue.Business.Services.IAuthServices;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Models.Auths;
using ServiceCatalogue.DataAccess.Repository.UserRepo;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class AuthServices : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthServices(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthModel> LoginAsync(LoginDto model)
    {
        var user = await _userRepository.GetUserByUserNameAsync(model.UserName);

        var authModel = new AuthModel
        {
            Message = "Login Failed!",
            IsAuthenticated = false
        };

        if (user == null)
        {
            authModel.Message = "This User Does Not Exist!";
            return authModel;
        }

        if (user.Valid == false)
        {
            authModel.Message = "This Account Is Not Active!";
            return authModel;
        }

        var token = GenerateJwtToken(user);
        var tokenExpiryMinutes = user.TokenExpiryMinutes > 0 ? user.TokenExpiryMinutes : 60;

        authModel.UserID = user.UserID;
        authModel.UserName = user.UserName;
        authModel.EmployeeName = user.EmployeeName;
        authModel.TypeID = user.TypeID;
        authModel.Valid = user.Valid;
        authModel.Message = "Login Successful!";
        authModel.IsAuthenticated = true;
        authModel.Token = token;
        authModel.ExpiresOn = DateTime.UtcNow.AddMinutes(tokenExpiryMinutes);

        return authModel;
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenExpiryMinutes = user.TokenExpiryMinutes > 0 ? user.TokenExpiryMinutes : 60;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Name, user.UserName ?? ""),
            new Claim(ClaimTypes.GivenName, user.EmployeeName ?? ""),
            new Claim(ClaimTypes.Role, user.TypeID.ToString() ?? "3"),
            new Claim("TokenExpiryMinutes", tokenExpiryMinutes.ToString()),
            new Claim("UseActiveDirectoryAuth", user.UseActiveDirectoryAuth.ToString()),
            new Claim("Environment", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development")
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JWT:Issuer"],
            audience: _configuration["JWT:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(tokenExpiryMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}


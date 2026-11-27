using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EntityFramework.Exceptions.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pr4VVG_API.Models;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services;

public class UserService
{
    private readonly MarketplaceContext _context;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public UserService(MarketplaceContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<(DTOs.UserLoginAnswer? Answer, string? Error)> RegisterAsync(DTOs.UserLoginRegister request)
    {
        if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrEmpty(request.Password))
            return (null, "Логин и пароль не могут быть пустыми");

        var user = new User
        {
            Login = request.Login,
            RoleId = Constants.Roles.User
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _context.Users.Add(user);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (UniqueConstraintException)
        {
            return (null, "Логин уже занят");
        }

        var created = await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstAsync(u => u.Id == user.Id);

        return (new DTOs.UserLoginAnswer { Token = GenerateJwtToken(created) }, null);
    }

    public async Task<DTOs.UserLoginAnswer?> LoginAsync(DTOs.UserLoginRegister request)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == request.Login);

        if (user == null)
            return null;

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
            return null;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _context.SaveChangesAsync();
        }

        return new DTOs.UserLoginAnswer { Token = GenerateJwtToken(user) };
    }

    public async Task<DTOs.User?> GetByIdAsync(int id)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user == null ? null : user.ToDto();
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"]
            ?? throw new InvalidOperationException("Не задан Jwt:Key в конфигурации.");
        var issuer = jwtSection["Issuer"];
        var audience = jwtSection["Audience"];
        var lifetimeMinutes = int.TryParse(jwtSection["LifetimeMinutes"], out var mins) ? mins : 1440;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, user.Role.Name)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(lifetimeMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

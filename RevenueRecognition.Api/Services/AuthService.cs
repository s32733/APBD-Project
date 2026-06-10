using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RevenueRecognition.Api.Auth;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Models;

namespace RevenueRecognition.Api.Services;

public class AuthService(AppDbContext db, IConfiguration configuration)
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(e => e.Login == request.Login)
                       ?? throw new BusinessException("Invalid login or password.", StatusCodes.Status401Unauthorized);

        if (!PasswordHasher.Verify(request.Password, employee.PasswordHash))
            throw new BusinessException("Invalid login or password.", StatusCodes.Status401Unauthorized);

        
        var key = configuration["Jwt:Key"]
                  ?? throw new InvalidOperationException("Missing Jwt:Key.");
        var issuer = configuration["Jwt:Issuer"]
                     ?? throw new InvalidOperationException("Missing Jwt:Issuer.");
        var audience = configuration["Jwt:Audience"]
                       ?? throw new InvalidOperationException("Missing Jwt:Audience.");
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

        
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, employee.Id.ToString()),
            new Claim(ClaimTypes.Name, employee.Login),
            new Claim(ClaimTypes.Role, employee.Role)
        };
        

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), employee.Role);
    }
}
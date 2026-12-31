
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class JwtService
{
    private readonly string keySecret =
        Environment.GetEnvironmentVariable("SECRET_KEY")
        ?? throw new Exception("SECRET_KEY est introuvable. Vérifie la configuration.");

    public string GenerateToken(Login user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.login),
            new Claim(ClaimTypes.Role, user.role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(keySecret)
        );

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: "api",
            audience: "api",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

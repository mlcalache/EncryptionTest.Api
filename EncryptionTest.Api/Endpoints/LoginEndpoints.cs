using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TestEncryption.Api;

public static class LoginEndpoints
{
    public static void MapLoginEndpoints(this WebApplication app)
    {
        app.MapPost("/login", (LoginRequest request, IConfiguration configuration) =>
        {
            var jwtKey = configuration["Jwt:Key"] 
                ?? throw new InvalidOperationException("JWT Key is not configured.");
            var jwtIssuer = configuration["Jwt:Issuer"] 
                ?? throw new InvalidOperationException("JWT Issuer is not configured.");
            var jwtAudience = configuration["Jwt:Audience"] 
                ?? throw new InvalidOperationException("JWT Audience is not configured.");

            // Validate credentials
            if (request.Username == "matheus" && request.Password == "calache")
            {
                // Create encryption key from password (in production, validate against stored hash first)
                var encryptionKey = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(request.Password));
                
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, request.Username),
                    new Claim(JwtRegisteredClaimNames.Sub, request.Username),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("encryption_key", encryptionKey) // Store encrypted key in token
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var expiryInMinutes = int.TryParse(configuration["Jwt:ExpiryInMinutes"], out var minutes) 
                    ? minutes 
                    : 60; // Default to 60 minutes if not configured

                var token = new JwtSecurityToken(
                    issuer: jwtIssuer,
                    audience: jwtAudience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
                    signingCredentials: credentials
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Results.Ok(new { token = tokenString });
            }

            return Results.Unauthorized();
        })
        .WithName("Login");
    }
}

public record LoginRequest(string Username, string Password);

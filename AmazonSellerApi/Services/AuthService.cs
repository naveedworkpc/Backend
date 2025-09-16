using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AmazonSellerApi.Data;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace AmazonSellerApi.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly AmazonSellerContext _context;

    public AuthService(IConfiguration configuration, AmazonSellerContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // TODO: Replace this with actual user validation from your AspNetUsers table
        // For testing purposes, we'll accept any username/password
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        var tokenExpirationHours = 24; // Token valid for 24 hours
        var expirationTime = DateTime.UtcNow.AddHours(tokenExpirationHours);

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured"));
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "User"),
            }),
            Expires = expirationTime,
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return new LoginResponse
        {
            Token = tokenHandler.WriteToken(token),
            Username = request.Username,
            ExpiresAt = expirationTime
        };
    }
}
using MaterialDefinitionService.Common.Models;
using MaterialDefinitionService.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MaterialDefinitionService.Api.Endpoints;

/// <summary>
/// Authentication endpoints for JWT token generation
/// </summary>
public static class AuthenticationEndpoints
{
    public static void MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/auth")
            .WithTags("Authentication")
            .AllowAnonymous();

        group.MapPost("/token", GenerateTokenAsync)
            .Produces<ApiResponse<TokenResponse>>(StatusCodes.Status200OK)
            .WithName("GenerateToken");
    }

    private static IResult GenerateTokenAsync(
        TokenRequest request,
        IOptions<JwtSettings> jwtSettings)
    {
        var settings = jwtSettings.Value;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, request.Username),
            new Claim(ClaimTypes.Email, request.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iss, settings.Issuer),
            new Claim(JwtRegisteredClaimNames.Aud, settings.Audience)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(settings.ExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        var response = new TokenResponse
        {
            Token = tokenString,
            ExpiresAt = expiresAt
        };

        return Results.Ok(ApiResponse<TokenResponse>.Success(
            response,
            "Token generated successfully"));
    }
}

public record TokenRequest(string Username, string Password);

public record TokenResponse
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
}

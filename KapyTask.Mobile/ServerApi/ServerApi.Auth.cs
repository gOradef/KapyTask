using KapyTask.Shared.Models;
using Shiny.Net.HttpServer;
using Shiny.Net.HttpServer.Jwt;
using Shiny.Net.HttpServer.Security;

namespace KapyTask.Mobile.ServerApi;

[Route("/api/auth")]
internal class ServerAuth(AuthService auth, JwtTokenGenerator tokens)
{
    /// <summary>Checks the password and issues a JWT</summary>
    [Post("/login")]
    [AllowAnonymous]
    [Produces(200, typeof(LoginResponse))]
    [Produces(401)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!await auth.VerifyAsync(request.Password))
            return new UnauthorizedResult();

        var descriptor = new JwtTokenDescriptor
        {
            Issuer = AuthService.Issuer,
            Audiences = { AuthService.Audience },
            Subject = "owner",
            Lifetime = AuthService.TokenLifetime
        };

        return new OkObjectResult(new LoginResponse
        {
            Token = tokens.Create(descriptor),
            ExpiresAt = DateTime.UtcNow + AuthService.TokenLifetime
        });
    }
}
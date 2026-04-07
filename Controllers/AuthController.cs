using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RevendaCarrosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // Rota de Login (POST: api/auth/login)
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Por enquanto, vamos usar um usuário fixo para teste
        // No futuro, buscaremos isso em uma tabela de 'Usuarios' no Neon
        if (request.Username == "admin" && request.Password == "123456")
        {
            var token = GerarTokenJWT(request.Username);
            return Ok(new { token });
        }

        return Unauthorized("Usuário ou senha inválidos.");
    }

    private string GerarTokenJWT(string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_KEY")!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: Environment.GetEnvironmentVariable("JWT_ISSUER"),
            audience: Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
            claims: claims,
            expires: DateTime.Now.AddHours(8), // Token vale por 8 horas
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// Pequena classe auxiliar para o corpo do login
public record LoginRequest(string Username, string Password);
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(
        SistemaGestionTramitesDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    /// <summary>
    /// Iniciar sesión
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        // Buscar usuario por username
        var user = await _context.AppUsers
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

        if (user == null)
        {
            return Unauthorized(new { error = "Usuario o contraseña incorrectos" });
        }

        // Verificar contraseña (simplificado - en producción usar BCrypt)
        // Por ahora, comparamos directamente (solo para desarrollo)
        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            // Si no hay PasswordHash, permitir login con cualquier password en desarrollo
            // En producción, esto debe ser obligatorio
        }
        else if (user.PasswordHash != request.Password)
        {
            return Unauthorized(new { error = "Usuario o contraseña incorrectos" });
        }

        // Obtener roles del usuario
        var roles = user.Roles.Select(r => r.Name).ToList();
        if (!roles.Any())
        {
            // Si no tiene roles, asignar rol por defecto según necesidad
            roles.Add("Applicant");
        }

        // Obtener áreas del usuario
        var areaIds = await _context.UserAreas
            .Where(ua => ua.UserId == user.UserId)
            .Select(ua => ua.AreaId.ToString())
            .ToListAsync();

        // Generar JWT
        var token = GenerateJwtToken(user.UserId, user.Username, roles, areaIds);

        return Ok(new LoginResponse
        {
            Token = token,
            ExpiresIn = 3600 // 1 hora
        });
    }

    private string GenerateJwtToken(Guid userId, string username, List<string> roles, List<string> areaIds)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
        var jwtAudience = _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim("userId", userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
        };

        // Agregar roles - usar ClaimTypes.Role para cada rol (se agrupan automáticamente en array)
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
        
        // También agregar como string separado por comas para compatibilidad con frontend
        if (roles.Any())
        {
            claims.Add(new Claim("roles", string.Join(",", roles)));
        }

        // Agregar áreas
        if (areaIds.Any())
        {
            claims.Add(new Claim("areaIds", string.Join(",", areaIds)));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}


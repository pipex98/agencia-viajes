using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Domain.ValueObjects;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace AgenciaViajes.Infrastructure.Authentication
{
    public class JwtProvider(IConfiguration configuration, ILogger<JwtProvider> _logger,
    AppDbContext context) 
    : IJwtProvider
    {
        public async Task<string> Create(Guid id, Email correoElectronico)
        {
            _logger.LogInformation("Iniciando la generación de token para el usuario con ID: {Id}", id);

            var secreyKey = configuration["Jwt:Secret"];

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secreyKey!));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            List<string> nombreRoles = await context.EmpleadoRoles
                .Where(e => e.IdEmpleado == id)
                .Select(er => er.Role.Nombre)
                .ToListAsync();

            List<Claim> claims = [
                new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, correoElectronico.Value)
            ];

            if (nombreRoles.Count != 0)
            {
                claims.AddRange(nombreRoles.Select(role => new Claim(ClaimTypes.Role, role)));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "Invitado"));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpirationInMinutes")),
                SigningCredentials = credentials,
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"]
            };

            _logger.LogInformation("Descriptor de token configurado con éxito para {Email}. Expiración establecida en {Expiracion} minutos.", correoElectronico.Value, configuration["Jwt:ExpirationInMinutes"]);

            var handler = new JsonWebTokenHandler();

            _logger.LogInformation("Token generado exitosamente para el usuario {Id}.", id);

            return handler.CreateToken(tokenDescriptor);
        }
    }
}

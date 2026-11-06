using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Repositorios;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace ApiInvestigacion.Servicios;

public class ServicioSesion : IServicioSesion
{
    private readonly IRepositorioSesion _repo;
    private readonly ConfiguracionJwt _config;

    public ServicioSesion(IRepositorioSesion repo, ConfiguracionJwt config)
    {
        _repo = repo;
        _config = config;
    }

    public async Task<SesionRespuesta?> IniciarSesionAsync(SesionCrear peticion)
    {
        var (usuario, roles) = await _repo.ObtenerUsuarioPorEmailAsync(peticion.Email!);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(peticion.Password!, usuario.Password))
            return null;

        var expira = DateTime.UtcNow.AddHours(1);
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config.Key);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Email),
            new(JwtRegisteredClaimNames.Email, usuario.Email)
        };
        
        foreach (var rol in roles)
            claims.Add(new Claim(ClaimTypes.Role, rol));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expira,
            Issuer = _config.Issuer,
            Audience = _config.Audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return new SesionRespuesta
        {
            Estado = 200,
            Mensaje = "Sesion iniciada.",
            Token = tokenHandler.WriteToken(token),
            Email = usuario.Email,
            Roles = roles,
            Expira = expira
        };
    }
}
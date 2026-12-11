using System.Security.Claims;
using System.Text;
using ChapterApi.Models;
using ChapterApi.Settings;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ChapterApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario);
}

public class TokenService(JwtSettings settings) : ITokenService
{
    public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
    {
        var expira = DateTime.UtcNow.AddMinutes(settings.ExpiraEmMinutos);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", usuario.Id.ToString()),
                new Claim("email", usuario.Email),
                new Claim("role", usuario.Perfil)
            ]),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Expires = expira,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expira);
    }
}

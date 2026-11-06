using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PokedexApi.Dados;
using PokedexApi.Excecoes;
using PokedexApi.Modelos;

namespace PokedexApi.Services;

public interface IAuthService
{
    /// <summary>Devolve o token, ou null se usuário/senha estiverem errados.</summary>
    Task<LoginResposta?> LoginAsync(LoginEntrada entrada);
}

public class AuthService : IAuthService
{
    private readonly PokedexContext _ctx;
    private readonly IConfiguration _config;

    public AuthService(PokedexContext ctx, IConfiguration config)
    {
        _ctx = ctx;
        _config = config;
    }

    public async Task<LoginResposta?> LoginAsync(LoginEntrada entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada.Login) || string.IsNullOrWhiteSpace(entrada.Senha))
            throw new ValidacaoException("Informe o usuário e a senha.");

        var usuario = await _ctx.Usuarios.FirstOrDefaultAsync(u => u.Login == entrada.Login);
        if (usuario is null || !SenhaHasher.Verificar(entrada.Senha, usuario.SenhaHash))
            return null;

        return GerarToken(usuario);
    }

    private LoginResposta GerarToken(Usuario usuario)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Chave"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiraEm = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiracaoMinutos"]!));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Login)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Emissor"],
            audience: _config["Jwt:Audiencia"],
            claims: claims,
            expires: expiraEm,
            signingCredentials: credenciais);

        return new LoginResposta(new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}

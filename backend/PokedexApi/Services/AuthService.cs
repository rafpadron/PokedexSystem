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

    /// <summary>Cria um novo usuário e já devolve o token de acesso.</summary>
    Task<LoginResposta> RegistrarAsync(LoginEntrada entrada);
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

    public async Task<LoginResposta> RegistrarAsync(LoginEntrada entrada)
    {
        var erros = new List<string>();
        var login = entrada.Login?.Trim() ?? string.Empty;

        if (login.Length < 3)
            erros.Add("O usuário deve ter pelo menos 3 caracteres.");
        if (string.IsNullOrWhiteSpace(entrada.Senha) || entrada.Senha.Length < 6)
            erros.Add("A senha deve ter pelo menos 6 caracteres.");
        if (erros.Count > 0)
            throw new ValidacaoException(erros);

        if (await _ctx.Usuarios.AnyAsync(u => u.Login == login))
            throw new ValidacaoException("Este usuário já existe.");

        var usuario = new Usuario { Login = login, SenhaHash = SenhaHasher.Gerar(entrada.Senha!) };
        _ctx.Usuarios.Add(usuario);
        await _ctx.SaveChangesAsync();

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

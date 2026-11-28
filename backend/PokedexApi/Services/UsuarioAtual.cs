using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PokedexApi.Services;

/// <summary>Id do usuário logado, lido do token JWT da requisição atual.</summary>
public interface IUsuarioAtual
{
    int Id { get; }
}

public class UsuarioAtual : IUsuarioAtual
{
    private readonly IHttpContextAccessor _http;

    public UsuarioAtual(IHttpContextAccessor http) => _http = http;

    public int Id
    {
        get
        {
            var usuario = _http.HttpContext?.User;
            // O handler JWT mapeia "sub" para NameIdentifier; o fallback cobre o caso sem mapeamento
            var valor = usuario?.FindFirstValue(ClaimTypes.NameIdentifier) ?? usuario?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return int.TryParse(valor, out var id)
                ? id
                : throw new UnauthorizedAccessException("Usuário não autenticado.");
        }
    }
}

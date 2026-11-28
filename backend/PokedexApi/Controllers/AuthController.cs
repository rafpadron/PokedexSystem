using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PokedexApi.Modelos;
using PokedexApi.Services;

namespace PokedexApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service) => _service = service;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginEntrada entrada)
    {
        var resposta = await _service.LoginAsync(entrada);
        if (resposta is null)
            return Unauthorized(new { erros = new[] { "Usuário ou senha inválidos." } });

        return Ok(resposta);
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] LoginEntrada entrada)
    {
        var resposta = await _service.RegistrarAsync(entrada);
        return Ok(resposta);
    }
}

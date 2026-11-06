using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PokedexApi.Modelos;
using PokedexApi.Services;

namespace PokedexApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TreinadoresController : ControllerBase
{
    private readonly ITreinadorService _service;

    public TreinadoresController(ITreinadorService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await _service.ObterAsync(id));

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] TreinadorEntrada entrada)
    {
        var criado = await _service.CriarAsync(entrada);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado); // 201 + Location
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] TreinadorEntrada entrada)
    {
        await _service.AtualizarAsync(id, entrada);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _service.ExcluirAsync(id);
        return NoContent();
    }

    [HttpGet("{id:int}/pokemons")]
    public async Task<IActionResult> ListarPokemons(int id) => Ok(await _service.ListarPokemonsAsync(id));

    [HttpGet("{id:int}/poder")]
    public async Task<IActionResult> ObterPoder(int id) => Ok(await _service.ObterPoderAsync(id));
}

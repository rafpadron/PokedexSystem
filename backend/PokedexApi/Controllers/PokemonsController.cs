using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PokedexApi.Modelos;
using PokedexApi.Services;

namespace PokedexApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PokemonsController : ControllerBase
{
    private readonly IPokemonService _service;

    public PokemonsController(IPokemonService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await _service.ObterAsync(id));

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] PokemonEntrada entrada)
    {
        var criado = await _service.CriarAsync(entrada);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado); // 201 + Location
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] PokemonEntrada entrada)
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
}

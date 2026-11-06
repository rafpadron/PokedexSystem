using PokedexApi.Excecoes;

namespace PokedexApi.Middleware;

/// <summary>Converte exceções em respostas HTTP: 400, 404 e (só para falhas inesperadas) 500.</summary>
public class TratamentoErrosMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoErrosMiddleware> _logger;

    public TratamentoErrosMiddleware(RequestDelegate proximo, ILogger<TratamentoErrosMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (ValidacaoException ex)
        {
            await Escrever(contexto, StatusCodes.Status400BadRequest, ex.Erros);
        }
        catch (NaoEncontradoException ex)
        {
            await Escrever(contexto, StatusCodes.Status404NotFound, new[] { ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado em {Metodo} {Caminho}", contexto.Request.Method, contexto.Request.Path);
            await Escrever(contexto, StatusCodes.Status500InternalServerError, new[] { "Erro interno do servidor." });
        }
    }

    private static Task Escrever(HttpContext contexto, int status, IEnumerable<string> erros)
    {
        if (contexto.Response.HasStarted) return Task.CompletedTask;
        contexto.Response.StatusCode = status;
        return contexto.Response.WriteAsJsonAsync(new { erros });
    }
}

namespace PokedexApi.Excecoes;

/// <summary>Registro inexistente -> HTTP 404.</summary>
public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string mensagem) : base(mensagem) { }
}

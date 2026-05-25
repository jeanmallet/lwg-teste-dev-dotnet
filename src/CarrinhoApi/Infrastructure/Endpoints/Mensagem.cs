namespace CarrinhoApi.Infrastructure.Endpoints;

/// <summary>
/// Helpers para padronizar respostas com corpo <c>{ "mensagem": "..." }</c> (RNF-10).
/// </summary>
public static class Mensagem
{
    public static IResult Ok(string mensagem) =>
        Results.Ok(new { mensagem });

    public static IResult NotFound(string mensagem) =>
        Results.NotFound(new { mensagem });
}

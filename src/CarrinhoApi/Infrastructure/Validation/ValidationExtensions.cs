using FluentValidation;

namespace CarrinhoApi.Infrastructure.Validation;

public static class ValidationExtensions
{
    /// <summary>
    /// Roda o validator. Se inválido, devolve 400 com corpo <c>{ "mensagem": "..." }</c>
    /// (RNF-10). Caso contrário, retorna <c>null</c> e o endpoint segue.
    /// </summary>
    public static async Task<IResult?> ValidateOrBadRequestAsync<T>(
        this IValidator<T> validator, T request, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (result.IsValid)
        {
            return null;
        }

        var mensagem = string.Join("; ", result.Errors.Select(e => e.ErrorMessage));
        return Results.BadRequest(new { mensagem });
    }
}

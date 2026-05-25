using CarrinhoApi.Infrastructure.Endpoints;
using CarrinhoApi.Infrastructure.Validation;
using FluentValidation;

namespace CarrinhoApi.Features.AtualizarItem;

internal static class AtualizarItemEndpoint
{
    public static IEndpointRouteBuilder MapAtualizarItem(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/carrinho/{id:int}", async (
                int id,
                AtualizarItemRequest request,
                IValidator<AtualizarItemRequest> validator,
                AtualizarItemHandler handler,
                CancellationToken cancellationToken) =>
            {
                var validation = await validator.ValidateOrBadRequestAsync(request, cancellationToken);
                if (validation is not null)
                {
                    return validation;
                }

                var item = await handler.HandleAsync(id, request, cancellationToken);
                return item is null
                    ? Mensagem.NotFound($"Item {id} não encontrado.")
                    : Results.Ok(new AtualizarItemResponse("Quantidade atualizada com sucesso", item));
            })
            .WithName("AtualizarItem")
            .WithTags("Carrinho")
            .Produces<AtualizarItemResponse>()
            .ProducesValidationProblem();

        return app;
    }
}

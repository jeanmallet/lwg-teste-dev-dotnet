using CarrinhoApi.Infrastructure.Validation;
using FluentValidation;

namespace CarrinhoApi.Features.AdicionarItem;

internal static class AdicionarItemEndpoint
{
    public static IEndpointRouteBuilder MapAdicionarItem(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/carrinho", async (
                AdicionarItemRequest request,
                IValidator<AdicionarItemRequest> validator,
                AdicionarItemHandler handler,
                CancellationToken cancellationToken) =>
            {
                var validation = await validator.ValidateOrBadRequestAsync(request, cancellationToken);
                if (validation is not null)
                {
                    return validation;
                }

                var item = await handler.HandleAsync(request, cancellationToken);
                var body = new AdicionarItemResponse("Item adicionado com sucesso", item);
                return Results.Created($"/api/carrinho/{item.Id}", body);
            })
            .WithName("AdicionarItem")
            .WithTags("Carrinho")
            .Produces<AdicionarItemResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        return app;
    }
}

using CarrinhoApi.Infrastructure.Endpoints;

namespace CarrinhoApi.Features.RemoverItem;

internal static class RemoverItemEndpoint
{
    public static IEndpointRouteBuilder MapRemoverItem(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/carrinho/{id:int}", async (
                int id,
                RemoverItemHandler handler,
                CancellationToken cancellationToken) =>
            {
                var removed = await handler.HandleAsync(id, cancellationToken);
                return removed
                    ? Mensagem.Ok("Item removido com sucesso")
                    : Mensagem.NotFound($"Item {id} não encontrado.");
            })
            .WithName("RemoverItem")
            .WithTags("Carrinho");

        return app;
    }
}

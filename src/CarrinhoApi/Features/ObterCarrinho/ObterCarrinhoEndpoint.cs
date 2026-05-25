namespace CarrinhoApi.Features.ObterCarrinho;

internal static class ObterCarrinhoEndpoint
{
    public static IEndpointRouteBuilder MapObterCarrinho(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/carrinho", async (
                ObterCarrinhoHandler handler,
                CancellationToken cancellationToken) =>
            {
                var response = await handler.HandleAsync(cancellationToken);
                return Results.Ok(response);
            })
            .WithName("ObterCarrinho")
            .WithTags("Carrinho")
            .Produces<ObterCarrinhoResponse>();

        return app;
    }
}

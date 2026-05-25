using CarrinhoApi.Features.AdicionarItem;
using CarrinhoApi.Features.AtualizarItem;
using CarrinhoApi.Features.ObterCarrinho;
using CarrinhoApi.Features.RemoverItem;
using FluentValidation;

namespace CarrinhoApi.Features;

public static class FeaturesExtensions
{
    /// <summary>Registra handlers e validators de todos os slices.</summary>
    public static IServiceCollection AddCarrinhoFeatures(this IServiceCollection services)
    {
        services.AddScoped<ObterCarrinhoHandler>();
        services.AddScoped<AdicionarItemHandler>();
        services.AddScoped<RemoverItemHandler>();
        services.AddScoped<AtualizarItemHandler>();

        services.AddValidatorsFromAssemblyContaining<Program>();
        return services;
    }

    /// <summary>Mapeia os 4 endpoints REST do carrinho.</summary>
    public static IEndpointRouteBuilder MapCarrinhoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapObterCarrinho();
        app.MapAdicionarItem();
        app.MapRemoverItem();
        app.MapAtualizarItem();
        return app;
    }
}

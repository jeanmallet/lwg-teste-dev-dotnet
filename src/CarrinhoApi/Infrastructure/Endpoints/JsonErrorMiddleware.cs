using Microsoft.AspNetCore.Diagnostics;

namespace CarrinhoApi.Infrastructure.Endpoints;

/// <summary>
/// Garante RNF-10: qualquer resposta de erro do pipeline (5xx não tratado,
/// rota inexistente, 405 etc.) sai como JSON com a forma <c>{ "mensagem": "..." }</c>.
/// Handlers de feature continuam responsáveis por seus próprios 400/404 — este
/// middleware só preenche os buracos.
/// </summary>
public static class JsonErrorMiddleware
{
    public static IApplicationBuilder UseJsonErrors(this WebApplication app)
    {
        app.UseExceptionHandler(branch => branch.Run(async context =>
        {
            var feature = context.Features.Get<IExceptionHandlerFeature>();
            var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
                .CreateLogger("CarrinhoApi.UnhandledException");
            logger.LogError(feature?.Error, "Unhandled exception em {Path}", context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(
                new { mensagem = "Erro interno no servidor." });
        }));

        app.UseStatusCodePages(async statusContext =>
        {
            var response = statusContext.HttpContext.Response;
            // Só sobrescreve quando ninguém preencheu o corpo (ex.: 404 de roteamento).
            if (response.ContentLength is null or 0
                && string.IsNullOrEmpty(response.ContentType))
            {
                response.ContentType = "application/json";
                var mensagem = response.StatusCode switch
                {
                    StatusCodes.Status404NotFound      => "Recurso não encontrado.",
                    StatusCodes.Status405MethodNotAllowed => "Método HTTP não permitido para este recurso.",
                    StatusCodes.Status415UnsupportedMediaType => "Content-Type não suportado.",
                    _ => $"Erro HTTP {response.StatusCode}.",
                };
                await response.WriteAsJsonAsync(new { mensagem });
            }
        });

        return app;
    }
}

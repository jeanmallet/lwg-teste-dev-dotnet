using System.Text.Encodings.Web;
using System.Text.Unicode;
using CarrinhoApi.Features;
using CarrinhoApi.Infrastructure.Database;
using CarrinhoApi.Infrastructure.Endpoints;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "CarrinhoWeb";

builder.Services.AddOpenApi();
builder.Services.AddDatabase();
builder.Services.AddCarrinhoFeatures();

// Serializa caracteres não-ASCII (acentos pt-BR) como UTF-8 cru em vez de \uXXXX.
builder.Services.ConfigureHttpJsonOptions(opt =>
    opt.SerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement));
builder.Services.AddCors(options =>
{
    // Array vazio no appsettings ainda materializa como `string[0]` (não `null`),
    // então tratamos "ausente OU vazio" como "use defaults".
    var configured = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
    var origins = configured is { Length: > 0 }
        ? configured
        : new[] { "http://localhost:5047", "http://localhost:8080" };

    options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins(origins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseJsonErrors();
app.UseHttpsRedirection();
app.UseCors(CorsPolicy);

app.MapCarrinhoEndpoints();

await using (var scope = app.Services.CreateAsyncScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync(app.Lifetime.ApplicationStopping);
}

await app.RunAsync();

public partial class Program;

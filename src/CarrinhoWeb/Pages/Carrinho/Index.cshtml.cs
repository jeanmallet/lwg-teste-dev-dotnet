using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarrinhoWeb.Pages.Carrinho;

public class IndexModel(IConfiguration configuration) : PageModel
{
    /// <summary>URL pública da API consumida pelo JavaScript no browser.</summary>
    public string ApiBaseUrl { get; private set; } = string.Empty;

    public void OnGet()
    {
        ApiBaseUrl = configuration["ApiBaseUrl"]?.TrimEnd('/') ?? string.Empty;
    }
}

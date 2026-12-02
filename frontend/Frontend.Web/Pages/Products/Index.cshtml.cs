using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class IndexModel : PageModel
{
    private readonly ProductApiClient _products;

    public IndexModel(ProductApiClient products)
    {
        _products = products;
    }

    [BindProperty(SupportsGet = true)]
    public string? Query { get; set; }

    public List<Product> Items { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            Query = Query?.Trim();
            Items = string.IsNullOrWhiteSpace(Query)
                ? await _products.GetAllAsync()
                : await _products.SearchAsync(Query);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Products could not be loaded. Please try again later.";
        }
    }
}
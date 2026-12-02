using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class CreateModel : PageModel
{
    private readonly ProductApiClient _products;

    public CreateModel(ProductApiClient products)
    {
        _products = products;
    }

    [BindProperty]
    public Product Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.ProductID = 0;
            var created = await _products.CreateAsync(Input);
            return RedirectToPage("./Details", new { id = created.ProductID });
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty,
                "The request could not be completed. Check the product list before trying again.");
            return Page();
        }
    }
}

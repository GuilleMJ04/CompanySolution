using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly ProductApiClient _products;

    public DeleteModel(ProductApiClient products)
    {
        _products = products;
    }

    public Product? Item { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            Item = await _products.GetByIdAsync(id);
            return Item is null ? NotFound() : Page();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "The product could not be loaded for deletion.";
            return Page();
        }
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            var deleted = await _products.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToPage("./Index");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Deletion could not be confirmed. Return to the list to check the current state.";
            return Page();
        }
    }
}
using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class EditModel : PageModel
{
    private readonly ProductApiClient _products;

    public EditModel(ProductApiClient products)
    {
        _products = products;
    }

    [BindProperty]
    public Product Input { get; set; } = new();

    public bool CanEdit { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var product = await _products.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            Input = product;
            CanEdit = true;
            return Page();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "The product could not be loaded for editing.";
            return Page();
        }
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        CanEdit = true;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.ProductID = id;
            var updated = await _products.UpdateAsync(id, Input);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToPage("./Details", new { id });
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty,
                "The update could not be confirmed. Check the product details before trying again.");
            return Page();
        }
    }
}



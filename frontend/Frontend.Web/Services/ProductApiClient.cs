using System.Net;
using System.Net.Http.Json;
using Frontend.Web.Models;

namespace Frontend.Web.Services;

public class ProductApiClient
{
    private readonly HttpClient _httpClient;

    public ProductApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Product>>("api/products")
            ?? new List<Product>();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/products/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>();
    }

    public async Task<Product> CreateAsync(Product product)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/products", product);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Product>()
            ?? throw new HttpRequestException("The API returned no created product.");
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", product);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/products/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<List<Product>> SearchAsync(string query)
    {
        var encodedQuery = Uri.EscapeDataString(query);

        return await _httpClient.GetFromJsonAsync<List<Product>>(
            $"api/products/search?query={encodedQuery}")
            ?? new List<Product>();
    }
}

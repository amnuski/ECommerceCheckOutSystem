using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using EcommerceCheckOut.MVC.Models; // Matches namespace from Product.cs

namespace EcommerceCheckOut.MVC.Services
{
    public class ProductApiService
    {
        private readonly HttpClient _httpClient;

        public ProductApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = await _httpClient.GetFromJsonAsync<List<Product>>("api/products");
            return products ?? new List<Product>();
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _httpClient.GetFromJsonAsync<Product>($"api/products/{productId}");
        }

    //     public async Task<(bool Success, string Message)> AddProductAsync(Product product)
    //     {
    //         try
    //         {
    //             var productList = new List<Product> { product };
    //             var response = await _httpClient.PostAsJsonAsync("api/Products/bulk", productList);

    //             if (response.IsSuccessStatusCode)
    //                 return (true, "Product added successfully!");

    //             var error = await response.Content.ReadAsStringAsync();
    //             return (false, $"API Error ({response.StatusCode}): {error}");
    //         }
    //         catch (HttpRequestException ex)
    //         {
    //             return (false, $"Connection error: {ex.Message}");
    //         }
    //         catch (System.Exception ex)
    //         {
    //             return (false, $"Unexpected error: {ex.Message}");
    //         }
    //     }
    }
}

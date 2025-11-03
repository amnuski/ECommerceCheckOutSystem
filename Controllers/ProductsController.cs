using Microsoft.AspNetCore.Mvc;
using EcommerceCheckOut.MVC.Services;
using EcommerceCheckOut.MVC.Models;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

public class ProductsController : Controller
{
    private readonly ProductApiService _productService;
    private readonly IWebHostEnvironment _environment;

    public ProductsController(ProductApiService productService, IWebHostEnvironment environment)
    {
        _productService = productService;
        _environment = environment;
    }

    // GET: /Products
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        return View(products);
    }

    // GET: /Products/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
            return NotFound();

        return View(product);
    }

    // GET: /Products/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Products/Create
//     [HttpPost]
// [ValidateAntiForgeryToken]
// public async Task<IActionResult> Create(Product product)
// {
//     if (!ModelState.IsValid)
//         return View(product);

//     var (success, message) = await _productService.AddProductAsync(product);

//     if (success)
//     {
//         TempData["SuccessMessage"] = message;
//         return RedirectToAction(nameof(Index));
//     }
//     else
//     {
//         TempData["ErrorMessage"] = message;
//         return View(product);
//     }
// }


}

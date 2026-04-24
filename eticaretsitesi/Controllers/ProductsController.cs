using Microsoft.AspNetCore.Mvc;
using eticaretsitesi.Services.Interfaces;
using System.Threading.Tasks;

namespace eticaretsitesi.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductsController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    // GET: /Products
    public async Task<IActionResult> Index(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, string? sort)
    {
        // View'a mevcut seçili filtreleri geri gönderelim ki formda kalmaya devam etsinler
        ViewBag.CurrentCategory = categoryId;
        ViewBag.CurrentSearch = search;
        ViewBag.CurrentMinPrice = minPrice;
        ViewBag.CurrentMaxPrice = maxPrice;
        ViewBag.CurrentSort = sort ?? "newest";

        // Sidebar için kategorileri çekelim
        ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();

        var products = await _productService.GetFilteredProductsAsync(categoryId, search, minPrice, maxPrice, sort);
        return View(products);
    }

    // GET: /Products/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}

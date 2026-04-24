using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System.Threading.Tasks;

namespace eticaretsitesi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public HomeController(
        ILogger<HomeController> logger,
        IProductService productService,
        ICategoryService categoryService)
    {
        _logger = logger;
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        // Anasayfada öne çıkan ürünler
        var products = await _productService.GetAllProductsAsync();
        
        // İsmi İndirim içeren ilk 8 ürünü 'öne çıkanlar' olarak filtreliyoruz.
        var featuredProducts = products.Where(p => p.Name != null && p.Name.Contains("İndirim")).Take(8);
        
        // Eğer indirimli ürün yoksa (örneğin seed çalışmadıysa), rastgele 8 ürün al
        if (!featuredProducts.Any())
        {
            featuredProducts = products.Take(8);
        }
        
        return View(featuredProducts);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

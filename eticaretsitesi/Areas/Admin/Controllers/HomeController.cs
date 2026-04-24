using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace eticaretsitesi.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    // GET: Admin/Home
    public IActionResult Index()
    {
        // İleride buraya Dashboard istatistikleri (Toplam ürün sayısı, toplam sipariş) eklenecek
        return View();
    }
}

using Microsoft.AspNetCore.Mvc;

namespace eticaretsitesi.Controllers;

public class PagesController : Controller
{
    public IActionResult About() => View();
    public IActionResult Careers() => View();
    public IActionResult Contact() => View();
    public IActionResult Sustainability() => View();
    public IActionResult FAQ() => View();
    public IActionResult Returns() => View();
    public IActionResult Shipping() => View();
    public IActionResult Guide() => View();
    public IActionResult Coupons() => View();
    public IActionResult SellOnNexa() => View();
}

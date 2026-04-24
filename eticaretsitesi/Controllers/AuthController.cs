using Microsoft.AspNetCore.Mvc;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace eticaretsitesi.Controllers;

public class AuthController : Controller
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: /Auth/Login
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // POST: /Auth/Login
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var isAuthorized = await _userService.ValidateUserAsync(email, password);

        if (isAuthorized)
        {
            var user = await _userService.GetUserByEmailAsync(email);
            
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserId", user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role?.Name ?? "Customer")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(claimsIdentity));

            var cartService = HttpContext.RequestServices.GetRequiredService<ICartService>();
            var sessionCartStr = HttpContext.Session.GetString("SessionCart");
            if (!string.IsNullOrEmpty(sessionCartStr))
            {
                var sessionCart = System.Text.Json.JsonSerializer.Deserialize<List<SessionCartItem>>(sessionCartStr);
                if (sessionCart != null && sessionCart.Count > 0)
                {
                    var dbCart = await cartService.GetCartByUserIdAsync(user.Id);
                    if (dbCart == null) dbCart = await cartService.CreateCartForUserAsync(user.Id);
                    
                    var productService = HttpContext.RequestServices.GetRequiredService<IProductService>();
                    foreach (var item in sessionCart)
                    {
                        var pDb = await productService.GetProductByIdAsync(item.ProductId);
                        if (pDb != null) await cartService.AddToCartAsync(dbCart.Id, item.ProductId, item.Quantity, pDb.Price);
                    }
                    HttpContext.Session.Remove("SessionCart");
                }
            }

            return RedirectToAction("Index", "Home"); 
        }

        ModelState.AddModelError(string.Empty, "Geçersiz E-Posta veya Şifre.");
        return View();
    }

    // GET: /Auth/Register
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // POST: /Auth/Register
    [HttpPost]
    public async Task<IActionResult> Register(User model)
    {
        if (ModelState.IsValid)
        {
            // Kullanıcı admin@admin.com ile kaydoluyorsa Admin (1), yoksa Müşteri (2) rolü atanır
            model.RoleId = (model.Email != null && model.Email.ToLower() == "admin@admin.com") ? 1 : 2; 

            await _userService.RegisterUserAsync(model);
            return RedirectToAction(nameof(Login));
        }

        return View(model);
    }

    // GET: /Auth/Logout
    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();

        return RedirectToAction("Index", "Home");
    }
}

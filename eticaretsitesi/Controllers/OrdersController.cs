using Microsoft.AspNetCore.Mvc;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace eticaretsitesi.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly ICartService _cartService;

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue("UserId") ?? "0");

    public OrdersController(IOrderService orderService, ICartService cartService)
    {
        _orderService = orderService;
        _cartService = cartService;
    }

    // GET: /Orders
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var orders = await _orderService.GetOrdersByUserIdAsync(userId);
        return View(orders);
    }

    // GET: /Orders/Checkout
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var userId = GetCurrentUserId();
        var cart = await _cartService.GetCartByUserIdAsync(userId);
        
        if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        return View(cart);
    }

    // POST: /Orders/Checkout
    [HttpPost]
    public async Task<IActionResult> Checkout(string shippingAddress, string cardName, string cardNumber, string expiry, string cvv)
    {
        var userId = GetCurrentUserId();
        var cart = await _cartService.GetCartByUserIdAsync(userId);

        if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
        {
            return RedirectToAction("Index", "Cart"); // Sepet boşsa Checkout yapılamaz
        }

        // Sepeti Siparişe Çevir
        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            Status = "Beklemede",
            OrderItems = cart.CartItems.Select(ci => new OrderItem
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                // Product'dan güncel fiyat alınabilir ya da CartItem'dan gelen veri ile
                Price = ci.Product?.Price ?? 0 
            }).ToList(),
            TotalPrice = cart.CartItems.Sum(ci => ci.Quantity * (ci.Product?.Price ?? 0))
        };

        await _orderService.CreateOrderAsync(order);

        // Sipariş başarılı, sepeti temizle
        await _cartService.ClearCartAsync(cart.Id);

        return RedirectToAction(nameof(Confirmation), new { id = order.Id });
    }

    // GET: /Orders/Confirmation/5
    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();

        return View(order);
    }
}

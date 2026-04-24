using Microsoft.AspNetCore.Mvc;
using eticaretsitesi.Services.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using eticaretsitesi.Models;

namespace eticaretsitesi.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly IProductService _productService;

    private int GetCurrentUserId()
    {
        var claim = User.FindFirstValue("UserId");
        if(string.IsNullOrEmpty(claim)) return 0;
        return int.Parse(claim);
    }

    private List<SessionCartItem> GetSessionCart()
    {
        var cartStr = HttpContext.Session.GetString("SessionCart");
        if (string.IsNullOrEmpty(cartStr)) return new List<SessionCartItem>();
        return JsonSerializer.Deserialize<List<SessionCartItem>>(cartStr) ?? new List<SessionCartItem>();
    }

    private void SaveSessionCart(List<SessionCartItem> cart)
    {
        var cartStr = JsonSerializer.Serialize(cart);
        HttpContext.Session.SetString("SessionCart", cartStr);
    }

    public CartController(ICartService cartService, IProductService productService)
    {
        _cartService = cartService;
        _productService = productService;
    }

    // GET: /Cart
    public async Task<IActionResult> Index()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = await _cartService.CreateCartForUserAsync(userId);
            }
            return View(cart);
        }
        else
        {
            var sessionItems = GetSessionCart();
            var cartItems = new List<CartItem>();
            foreach(var item in sessionItems)
            {
                var product = await _productService.GetProductByIdAsync(item.ProductId);
                if(product != null)
                {
                   cartItems.Add(new CartItem { ProductId = item.ProductId, Quantity = item.Quantity, Product = product });
                }
            }
            var cart = new Cart { CartItems = cartItems };
            return View(cart);
        }
    }

    // POST: /Cart/Add
    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null) return NotFound("Ürün bulunamadı.");

        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null) cart = await _cartService.CreateCartForUserAsync(userId);
            await _cartService.AddToCartAsync(cart.Id, productId, quantity, product.Price);
        }
        else
        {
            var sessionCart = GetSessionCart();
            var existingItem = sessionCart.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null) existingItem.Quantity += quantity;
            else sessionCart.Add(new SessionCartItem { ProductId = productId, Quantity = quantity });
            SaveSessionCart(sessionCart);
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Remove
    [HttpPost]
    public async Task<IActionResult> Remove(int cartItemId, int productId = 0)
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            await _cartService.RemoveFromCartAsync(cartItemId);
        }
        else
        {
            var sessionCart = GetSessionCart();
            var item = sessionCart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                sessionCart.Remove(item);
                SaveSessionCart(sessionCart);
            }
        }
        return RedirectToAction(nameof(Index));
    }

    // --- AJAX METOTLARI ---

    // GET: /Cart/GetCartPartial
    [HttpGet]
    public async Task<IActionResult> GetCartPartial()
    {
        Cart cart;
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userId = GetCurrentUserId();
            cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null) cart = await _cartService.CreateCartForUserAsync(userId);
        }
        else
        {
            var sessionItems = GetSessionCart();
            var cartItems = new List<CartItem>();
            foreach(var item in sessionItems)
            {
                var product = await _productService.GetProductByIdAsync(item.ProductId);
                if(product != null)
                {
                   cartItems.Add(new CartItem { ProductId = item.ProductId, Quantity = item.Quantity, Product = product });
                }
            }
            cart = new Cart { CartItems = cartItems };
        }
        return PartialView("_CartOffcanvasPartial", cart);
    }

    // POST: /Cart/AddAjax
    [HttpPost]
    public async Task<IActionResult> AddAjax(int productId, int quantity = 1)
    {
        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null) return NotFound("Ürün bulunamadı.");

        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null) cart = await _cartService.CreateCartForUserAsync(userId);
            await _cartService.AddToCartAsync(cart.Id, productId, quantity, product.Price);
        }
        else
        {
            var sessionCart = GetSessionCart();
            var existingItem = sessionCart.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null) existingItem.Quantity += quantity;
            else sessionCart.Add(new SessionCartItem { ProductId = productId, Quantity = quantity });
            SaveSessionCart(sessionCart);
        }

        return await GetCartPartial();
    }

    // POST: /Cart/RemoveAjax
    [HttpPost]
    public async Task<IActionResult> RemoveAjax(int cartItemId, int productId = 0)
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            await _cartService.RemoveFromCartAsync(cartItemId);
        }
        else
        {
            var sessionCart = GetSessionCart();
            var item = sessionCart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                sessionCart.Remove(item);
                SaveSessionCart(sessionCart);
            }
        }
        return await GetCartPartial();
    }
}

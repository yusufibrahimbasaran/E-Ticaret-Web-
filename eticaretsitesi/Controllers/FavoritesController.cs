using eticaretsitesi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eticaretsitesi.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        // GET: /Favorites
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
            return View(favorites);
        }

        // POST: /Favorites/Toggle
        [HttpPost]
        public async Task<IActionResult> Toggle(int productId)
        {
            if (!User.Identity?.IsAuthenticated ?? false)
            {
                return Json(new { success = false, message = "Lütfen önce giriş yapınız.", redirect = true });
            }

            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            bool isAdded = await _favoriteService.ToggleFavoriteAsync(userId, productId);

            return Json(new { success = true, isAdded = isAdded });
        }

        // GET: /Favorites/GetStatus (Opsiyonel: JS için)
        [HttpGet]
        public async Task<IActionResult> GetStatus()
        {
            if (!User.Identity?.IsAuthenticated ?? false) return Json(new int[] { });

            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var ids = await _favoriteService.GetUserFavoriteProductIdsAsync(userId);
            return Json(ids);
        }
    }
}

using eticaretsitesi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace eticaretsitesi.ViewComponents
{
    public class CategoryNavigationViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public CategoryNavigationViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }
    }
}

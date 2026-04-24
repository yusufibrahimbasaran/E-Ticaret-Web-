using Microsoft.AspNetCore.Mvc;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using eticaretsitesi.DTOs;
using System.Collections.Generic;

namespace eticaretsitesi.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoriesController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    // GET: Admin/Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
        return View(categoryDtos);
    }

    // GET: Admin/Categories/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Admin/Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryDto categoryDto)
    {
        if (ModelState.IsValid)
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _categoryService.AddCategoryAsync(category);
            return RedirectToAction(nameof(Index));
        }
        return View(categoryDto);
    }

    // GET: Admin/Categories/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);
        if (category == null) return NotFound();

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return View(categoryDto);
    }

    // POST: Admin/Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryDto categoryDto)
    {
        if (id != categoryDto.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();

            _mapper.Map(categoryDto, category);
            await _categoryService.UpdateCategoryAsync(category);
            return RedirectToAction(nameof(Index));
        }
        return View(categoryDto);
    }

    // GET: Admin/Categories/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);
        if (category == null) return NotFound();

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return View(categoryDto);
    }

    // POST: Admin/Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _categoryService.DeleteCategoryAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

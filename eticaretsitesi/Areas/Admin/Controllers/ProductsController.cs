using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IBrandService _brandService;
    private readonly IMapper _mapper;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IBrandService brandService,
        IMapper mapper)
    {
        _productService = productService;
        _categoryService = categoryService;
        _brandService = brandService;
        _mapper = mapper;
    }

    // GET: Admin/Products
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
        return View(productDtos);
    }

    // GET: Admin/Products/Create
    public async Task<IActionResult> Create()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        var brands = await _brandService.GetAllBrandsAsync();

        ViewBag.CategoryId = new SelectList(categories, "Id", "Name");
        ViewBag.BrandId = new SelectList(brands, "Id", "Name");

        return View();
    }

    // POST: Admin/Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateDto productDto)
    {
        if (ModelState.IsValid)
        {
            var product = _mapper.Map<Product>(productDto);
            await _productService.AddProductAsync(product);
            return RedirectToAction(nameof(Index));
        }

        var categories = await _categoryService.GetAllCategoriesAsync();
        var brands = await _brandService.GetAllBrandsAsync();

        ViewBag.CategoryId = new SelectList(categories, "Id", "Name", productDto.CategoryId);
        ViewBag.BrandId = new SelectList(brands, "Id", "Name", productDto.BrandId);
        
        return View(productDto);
    }

    // GET: Admin/Products/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();

        var productDto = _mapper.Map<ProductCreateDto>(product);

        var categories = await _categoryService.GetAllCategoriesAsync();
        var brands = await _brandService.GetAllBrandsAsync();

        ViewBag.CategoryId = new SelectList(categories, "Id", "Name", productDto.CategoryId);
        ViewBag.BrandId = new SelectList(brands, "Id", "Name", productDto.BrandId);

        return View(productDto);
    }

    // POST: Admin/Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductCreateDto productDto)
    {
        if (id != productDto.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            // Map updated properties from DTO to existing Product entity
            _mapper.Map(productDto, product);

            await _productService.UpdateProductAsync(product);
            return RedirectToAction(nameof(Index));
        }

        var categories = await _categoryService.GetAllCategoriesAsync();
        var brands = await _brandService.GetAllBrandsAsync();

        ViewBag.CategoryId = new SelectList(categories, "Id", "Name", productDto.CategoryId);
        ViewBag.BrandId = new SelectList(brands, "Id", "Name", productDto.BrandId);

        return View(productDto);
    }

    // GET: Admin/Products/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();

        var productDto = _mapper.Map<ProductDto>(product);

        return View(productDto);
    }

    // POST: Admin/Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _productService.DeleteProductAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

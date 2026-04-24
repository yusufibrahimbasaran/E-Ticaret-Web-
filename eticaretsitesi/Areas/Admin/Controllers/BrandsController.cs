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
public class BrandsController : Controller
{
    private readonly IBrandService _brandService;
    private readonly IMapper _mapper;

    public BrandsController(IBrandService brandService, IMapper mapper)
    {
        _brandService = brandService;
        _mapper = mapper;
    }

    // GET: Admin/Brands
    public async Task<IActionResult> Index()
    {
        var brands = await _brandService.GetAllBrandsAsync();
        var brandDtos = _mapper.Map<IEnumerable<BrandDto>>(brands);
        return View(brandDtos);
    }

    // GET: Admin/Brands/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Admin/Brands/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BrandDto brandDto)
    {
        if (ModelState.IsValid)
        {
            var brand = _mapper.Map<Brand>(brandDto);
            await _brandService.AddBrandAsync(brand);
            return RedirectToAction(nameof(Index));
        }
        return View(brandDto);
    }

    // GET: Admin/Brands/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _brandService.GetBrandByIdAsync(id);
        if (brand == null) return NotFound();

        var brandDto = _mapper.Map<BrandDto>(brand);
        return View(brandDto);
    }

    // POST: Admin/Brands/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BrandDto brandDto)
    {
        if (id != brandDto.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var brand = await _brandService.GetBrandByIdAsync(id);
            if (brand == null) return NotFound();

            _mapper.Map(brandDto, brand);
            await _brandService.UpdateBrandAsync(brand);
            return RedirectToAction(nameof(Index));
        }
        return View(brandDto);
    }

    // GET: Admin/Brands/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _brandService.GetBrandByIdAsync(id);
        if (brand == null) return NotFound();

        var brandDto = _mapper.Map<BrandDto>(brand);
        return View(brandDto);
    }

    // POST: Admin/Brands/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _brandService.DeleteBrandAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

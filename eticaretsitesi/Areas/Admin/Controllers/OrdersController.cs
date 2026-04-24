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
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;

    public OrdersController(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }

    // GET: Admin/Orders
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(orders);
        return View(orderDtos);
    }

    // GET: Admin/Orders/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();

        var orderDto = _mapper.Map<OrderDto>(order);
        return View(orderDto);
    }

    // POST: Admin/Orders/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        if (string.IsNullOrEmpty(status))
        {
            return BadRequest("Durum bilgisi boş olamaz.");
        }

        var order = await _orderService.UpdateOrderStatusAsync(id, status);
        if (order == null) return NotFound();

        return RedirectToAction(nameof(Details), new { id = order.Id });
    }
}

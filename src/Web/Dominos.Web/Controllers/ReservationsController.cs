using Microsoft.AspNetCore.Mvc;
using Dominos.Web.Models;
using Dominos.Web.Services;

namespace Dominos.Web.Controllers;

public class ReservationsController : Controller
{
    private readonly ReservationApiService _reservationApi;

    public ReservationsController(ReservationApiService reservationApi)
    {
        _reservationApi = reservationApi;
    }

    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
    {
        var (items, total) = await _reservationApi.GetAllWithTotalAsync(search, page, pageSize);
        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalCount = total;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var reservation = await _reservationApi.GetByIdAsync(id);
        if (reservation == null)
            return NotFound();
        return View(reservation);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ReservationViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _reservationApi.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var reservation = await _reservationApi.GetByIdAsync(id);
        if (reservation == null)
            return NotFound();
        return View(reservation);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ReservationViewModel model)
    {
        if (id != model.Id)
            return BadRequest();
        if (ModelState.IsValid)
        {
            await _reservationApi.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _reservationApi.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

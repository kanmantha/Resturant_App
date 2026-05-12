using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Dominos.Web.Models;
using Dominos.Web.Services;

namespace Dominos.Web.Controllers;

public class MenuController : Controller
{
    private readonly MenuApiService _menuApi;

    public MenuController(MenuApiService menuApi)
    {
        _menuApi = menuApi;
    }

    public async Task<IActionResult> Index(string? category, string? search)
    {
        var items = await _menuApi.GetAllAsync(category, search);
        ViewBag.CurrentCategory = category;
        ViewBag.CurrentSearch = search;
        return View(items);
    }

    [Authorize]
    public IActionResult Create()
    {
        return View(new MenuItemViewModel { IsAvailable = true });
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(MenuItemViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _menuApi.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _menuApi.GetByIdAsync(id);
        if (item == null)
            return NotFound();
        return View(item);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, MenuItemViewModel model)
    {
        if (id != model.Id)
            return BadRequest();
        if (ModelState.IsValid)
        {
            await _menuApi.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _menuApi.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

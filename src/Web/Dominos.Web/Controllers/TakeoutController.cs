using Microsoft.AspNetCore.Mvc;
using Dominos.Web.Models;
using Dominos.Web.Services;

namespace Dominos.Web.Controllers;

public class TakeoutController : Controller
{
    private readonly TakeoutApiService _takeoutApi;
    private readonly MenuApiService _menuApi;

    public TakeoutController(TakeoutApiService takeoutApi, MenuApiService menuApi)
    {
        _takeoutApi = takeoutApi;
        _menuApi = menuApi;
    }

    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
    {
        var (items, total) = await _takeoutApi.GetAllWithTotalAsync(search, page, pageSize);
        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalCount = total;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _takeoutApi.GetByIdAsync(id);
        if (order == null)
            return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Create(int? menuItemId)
    {
        var menuItems = await _menuApi.GetAllAsync();
        ViewBag.MenuItems = menuItems;
        ViewBag.PreselectedItemId = menuItemId;
        return View(new TakeoutViewModel
        {
            OrderDate = DateTime.Now,
            PickupTime = DateTime.Now.AddHours(1),
            Items = menuItemId.HasValue ? new List<TakeoutItemViewModel>
            {
                new() { MenuItemId = menuItemId.Value, Quantity = 1 }
            } : new List<TakeoutItemViewModel>()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(TakeoutViewModel model, Dictionary<int, int> quantities)
    {
        ModelState.Remove("Items");
        if (ModelState.IsValid)
        {
            var menuItems = await _menuApi.GetAllAsync();
            model.Items = quantities
                .Where(q => q.Value > 0)
                .Select(q =>
                {
                    var menuItem = menuItems.FirstOrDefault(m => m.Id == q.Key);
                    return new TakeoutItemViewModel
                    {
                        MenuItemId = q.Key,
                        ItemName = menuItem?.Name ?? $"Item #{q.Key}",
                        Quantity = q.Value,
                        UnitPrice = menuItem?.Price ?? 0
                    };
                }).ToList();

            if (model.Items.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one item.");
                ViewBag.MenuItems = menuItems;
                return View(model);
            }

            model.TotalAmount = model.Items.Sum(i => i.Quantity * i.UnitPrice);
            model.Status = "Placed";
            try
            {
                await _takeoutApi.CreateAsync(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to create takeout: {ex.Message}");
                ViewBag.MenuItems = menuItems;
                return View(model);
            }
        }
        ViewBag.MenuItems = await _menuApi.GetAllAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        await _takeoutApi.UpdateStatusAsync(id, status);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _takeoutApi.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

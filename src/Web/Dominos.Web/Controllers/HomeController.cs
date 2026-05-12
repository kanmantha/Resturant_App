// Dominos.Web - Home controller for the main landing page
// Also serves the Privacy policy and Error pages

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Dominos.Web.Models;

namespace Dominos.Web.Controllers;

/// <summary>
/// Handles the home page, privacy policy, and error display
/// </summary>
public class HomeController : Controller
{
    /// <summary>GET / - Landing page with navigation to all features</summary>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>GET /Home/Privacy - Privacy policy page</summary>
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>GET /Home/Error - Error page with request ID for debugging</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

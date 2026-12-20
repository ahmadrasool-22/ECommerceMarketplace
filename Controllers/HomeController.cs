using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize]
    public IActionResult ProtectedTest()
    {
        return Content($"Access granted! Authenticated User: {User.Identity?.Name}");
    }

    [Authorize(Roles = "Administrator")]
    public IActionResult AdminTest()
    {
        return Content($"Admin access granted to: {User.Identity?.Name}");
    }

    [Authorize(Roles = "Seller")]
    public IActionResult SellerTest()
    {
        return Content($"Seller access granted to: {User.Identity?.Name}");
    }

    [Authorize(Roles = "Customer")]
    public IActionResult CustomerTest()
    {
        return Content($"Customer access granted to: {User.Identity?.Name}");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

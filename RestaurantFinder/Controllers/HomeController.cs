using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinder.Models;
using RestaurantFinder.Services;

namespace RestaurantFinder.Controllers;

public class HomeController : Controller
{
    private readonly MongoDbService _mongo;

    public HomeController(MongoDbService mongo) => _mongo = mongo;

    public async Task<IActionResult> Index()
    {
        var dashboard = await _mongo.GetDashboardAsync();
        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

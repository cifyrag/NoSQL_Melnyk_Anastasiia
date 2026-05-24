using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using RestaurantFinder.Models;
using RestaurantFinder.Services;

namespace RestaurantFinder.Controllers;

public class RestaurantsController : Controller
{
    private readonly MongoDbService _mongo;

    public RestaurantsController(MongoDbService mongo) => _mongo = mongo;

    // GET: Restaurants
    public async Task<IActionResult> Index(string? search, string? categoryId, int? minRating, int? priceLevel)
    {
        var restaurants = await _mongo.SearchRestaurantsAsync(search, categoryId, minRating, priceLevel);
        var categories = await _mongo.Categories.Find(_ => true).ToListAsync();

        var vm = new RestaurantSearchViewModel
        {
            SearchTerm = search,
            CategoryId = categoryId,
            MinRating = minRating,
            PriceLevel = priceLevel,
            Restaurants = restaurants,
            Categories = categories
        };
        return View(vm);
    }

    // GET: Restaurants/Details/id
    public async Task<IActionResult> Details(string id)
    {
        var restaurant = await _mongo.Restaurants.Find(r => r.Id == id).FirstOrDefaultAsync();
        if (restaurant == null) return NotFound();

        var category = await _mongo.Categories.Find(c => c.Id == restaurant.CategoryId).FirstOrDefaultAsync();
        restaurant.CategoryName = category?.Name;

        var reviews = await _mongo.Reviews.Find(r => r.RestaurantId == id)
            .SortByDescending(r => r.CreatedAt).ToListAsync();

        ViewBag.Reviews = reviews;
        return View(restaurant);
    }

    // GET: Restaurants/Create
    public async Task<IActionResult> Create()
    {
        var categories = await _mongo.Categories.Find(_ => true).ToListAsync();
        return View(new RestaurantFormViewModel { Categories = categories });
    }

    // POST: Restaurants/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RestaurantFormViewModel vm)
    {
        var r = vm.Restaurant;
        r.CreatedAt = DateTime.UtcNow;
        r.UpdatedAt = DateTime.UtcNow;
        await _mongo.Restaurants.InsertOneAsync(r);
        return RedirectToAction(nameof(Details), new { id = r.Id });
    }

    // GET: Restaurants/Edit/id
    public async Task<IActionResult> Edit(string id)
    {
        var restaurant = await _mongo.Restaurants.Find(r => r.Id == id).FirstOrDefaultAsync();
        if (restaurant == null) return NotFound();

        var categories = await _mongo.Categories.Find(_ => true).ToListAsync();
        return View(new RestaurantFormViewModel { Restaurant = restaurant, Categories = categories });
    }

    // POST: Restaurants/Edit/id
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, RestaurantFormViewModel vm)
    {
        var r = vm.Restaurant;
        r.Id = id;
        r.UpdatedAt = DateTime.UtcNow;

        var update = Builders<Restaurant>.Update
            .Set(x => x.Name, r.Name)
            .Set(x => x.Address, r.Address)
            .Set(x => x.Cuisine, r.Cuisine)
            .Set(x => x.CategoryId, r.CategoryId)
            .Set(x => x.Rating, r.Rating)
            .Set(x => x.PriceLevel, r.PriceLevel)
            .Set(x => x.Phone, r.Phone)
            .Set(x => x.Website, r.Website)
            .Set(x => x.Location, r.Location)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongo.Restaurants.UpdateOneAsync(x => x.Id == id, update);
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: Restaurants/Delete/id
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        await _mongo.Restaurants.DeleteOneAsync(r => r.Id == id);
        await _mongo.Reviews.DeleteManyAsync(r => r.RestaurantId == id);
        return RedirectToAction(nameof(Index));
    }

    // GET: Restaurants/Map
    public async Task<IActionResult> Map()
    {
        var restaurants = await _mongo.Restaurants.Find(_ => true).ToListAsync();
        return View(restaurants);
    }

    // GET: Restaurants/Nearby
    public IActionResult Nearby() => View(new NearbySearchViewModel());

    // POST: Restaurants/Nearby
    [HttpPost]
    public async Task<IActionResult> Nearby(NearbySearchViewModel vm)
    {
        vm.Restaurants = await _mongo.FindNearbyAsync(vm.Longitude, vm.Latitude, vm.RadiusKm);
        return View(vm);
    }

    // API endpoint for map data
    [HttpGet]
    public async Task<IActionResult> GetAllJson()
    {
        var restaurants = await _mongo.Restaurants.Find(_ => true).ToListAsync();
        return Json(restaurants.Select(r => new
        {
            r.Id,
            r.Name,
            r.Address,
            r.Cuisine,
            r.Rating,
            Lat = r.Location.Coordinates[1],
            Lng = r.Location.Coordinates[0],
            LocationDescription = r.Location.Description
        }));
    }
}

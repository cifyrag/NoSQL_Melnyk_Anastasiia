using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using RestaurantFinder.Models;
using RestaurantFinder.Services;

namespace RestaurantFinder.Controllers;

public class CategoriesController : Controller
{
    private readonly MongoDbService _mongo;

    public CategoriesController(MongoDbService mongo) => _mongo = mongo;

    public async Task<IActionResult> Index()
    {
        var categories = await _mongo.Categories.Find(_ => true).ToListAsync();
        return View(categories);
    }

    public IActionResult Create() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        await _mongo.Categories.InsertOneAsync(category);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        var category = await _mongo.Categories.Find(c => c.Id == id).FirstOrDefaultAsync();
        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Category category)
    {
        var update = Builders<Category>.Update
            .Set(c => c.Name, category.Name)
            .Set(c => c.Description, category.Description);
        await _mongo.Categories.UpdateOneAsync(c => c.Id == id, update);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        await _mongo.Categories.DeleteOneAsync(c => c.Id == id);
        return RedirectToAction(nameof(Index));
    }
}

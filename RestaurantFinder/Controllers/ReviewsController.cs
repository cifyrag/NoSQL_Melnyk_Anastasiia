using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using RestaurantFinder.Models;
using RestaurantFinder.Services;

namespace RestaurantFinder.Controllers;

public class ReviewsController : Controller
{
    private readonly MongoDbService _mongo;

    public ReviewsController(MongoDbService mongo) => _mongo = mongo;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Review review)
    {
        review.CreatedAt = DateTime.UtcNow;
        await _mongo.Reviews.InsertOneAsync(review);

        var reviews = await _mongo.Reviews.Find(r => r.RestaurantId == review.RestaurantId).ToListAsync();
        var avgRating = reviews.Average(r => r.Rating);
        await _mongo.Restaurants.UpdateOneAsync(
            r => r.Id == review.RestaurantId,
            Builders<Restaurant>.Update.Set(r => r.Rating, Math.Round(avgRating, 1)));

        return RedirectToAction("Details", "Restaurants", new { id = review.RestaurantId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, string restaurantId)
    {
        await _mongo.Reviews.DeleteOneAsync(r => r.Id == id);

        var reviews = await _mongo.Reviews.Find(r => r.RestaurantId == restaurantId).ToListAsync();
        if (reviews.Count > 0)
        {
            var avgRating = reviews.Average(r => r.Rating);
            await _mongo.Restaurants.UpdateOneAsync(
                r => r.Id == restaurantId,
                Builders<Restaurant>.Update.Set(r => r.Rating, Math.Round(avgRating, 1)));
        }

        return RedirectToAction("Details", "Restaurants", new { id = restaurantId });
    }
}

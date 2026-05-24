using MongoDB.Bson;
using MongoDB.Driver;
using RestaurantFinder.Models;

namespace RestaurantFinder.Services;

public class MongoDbService
{
    private readonly IMongoDatabase _database;
    public IMongoCollection<Restaurant> Restaurants { get; }
    public IMongoCollection<Review> Reviews { get; }
    public IMongoCollection<Category> Categories { get; }

    public MongoDbService(IConfiguration config)
    {
        var connectionString = config.GetValue<string>("MongoDB:ConnectionString") ?? "mongodb://localhost:27017";
        var databaseName = config.GetValue<string>("MongoDB:DatabaseName") ?? "restaurant_finder";

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);

        Restaurants = _database.GetCollection<Restaurant>("restaurants");
        Reviews = _database.GetCollection<Review>("reviews");
        Categories = _database.GetCollection<Category>("categories");
    }

    public async Task SeedDataAsync()
    {
        if (await Categories.CountDocumentsAsync(FilterDefinition<Category>.Empty) > 0)
            return;

        var categories = new List<Category>
        {
            new() { Name = "Ресторан", Description = "Заклад з повноцінним обслуговуванням" },
            new() { Name = "Кафе", Description = "Невеликий затишний заклад" },
            new() { Name = "Фаст-фуд", Description = "Заклад швидкого харчування" },
            new() { Name = "Піцерія", Description = "Спеціалізується на піці" },
            new() { Name = "Кав'ярня", Description = "Кава та десерти" },
        };
        await Categories.InsertManyAsync(categories);

        var restaurants = new List<Restaurant>
        {
            new()
            {
                Name = "Пузата Хата", Address = "вул. Хрещатик, 15, Київ", Cuisine = "Українська",
                CategoryId = categories[0].Id!, Rating = 4.2, PriceLevel = 1, Phone = "+380441234567",
                Location = new GeoLocation { Coordinates = new[] { 30.5234, 50.4501 }, Description = "Центр Хрещатика, біля станції метро" }
            },
            new()
            {
                Name = "Київська перепічка", Address = "вул. Хрещатик, 3, Київ", Cuisine = "Стріт-фуд",
                CategoryId = categories[2].Id!, Rating = 4.5, PriceLevel = 1, Phone = "+380441112233",
                Location = new GeoLocation { Coordinates = new[] { 30.5215, 50.4488 }, Description = "Початок Хрещатика, біля Майдану" }
            },
            new()
            {
                Name = "Musafir", Address = "вул. Сагайдачного, 29, Київ", Cuisine = "Кримськотатарська",
                CategoryId = categories[0].Id!, Rating = 4.7, PriceLevel = 2, Phone = "+380445556677",
                Website = "https://musafir.com.ua",
                Location = new GeoLocation { Coordinates = new[] { 30.5180, 50.4620 }, Description = "Подільський район, вулиця Сагайдачного" }
            },
            new()
            {
                Name = "Napule", Address = "вул. Хорива, 4, Київ", Cuisine = "Італійська",
                CategoryId = categories[3].Id!, Rating = 4.6, PriceLevel = 2, Phone = "+380447778899",
                Location = new GeoLocation { Coordinates = new[] { 30.5160, 50.4650 }, Description = "Поділ, поруч з Контрактовою площею" }
            },
            new()
            {
                Name = "McDonald's", Address = "вул. Хрещатик, 19, Київ", Cuisine = "Фаст-фуд",
                CategoryId = categories[2].Id!, Rating = 3.8, PriceLevel = 1, Phone = "+380449998877",
                Location = new GeoLocation { Coordinates = new[] { 30.5250, 50.4510 }, Description = "Хрещатик, навпроти ЦУМу" }
            },
            new()
            {
                Name = "Aroma Kava", Address = "вул. Сагайдачного, 10, Київ", Cuisine = "Кава та десерти",
                CategoryId = categories[4].Id!, Rating = 4.3, PriceLevel = 1, Phone = "+380443332211",
                Location = new GeoLocation { Coordinates = new[] { 30.5195, 50.4600 }, Description = "Поділ, біля Поштової площі" }
            },
            new()
            {
                Name = "Канапа", Address = "вул. Андріївський узвіз, 19, Київ", Cuisine = "Українська",
                CategoryId = categories[0].Id!, Rating = 4.8, PriceLevel = 3, Phone = "+380441239876",
                Website = "https://kanapa.com.ua",
                Location = new GeoLocation { Coordinates = new[] { 30.5130, 50.4595 }, Description = "Андріївський узвіз, історичний центр" }
            },
            new()
            {
                Name = "Lviv Croissants", Address = "вул. Велика Васильківська, 52, Київ", Cuisine = "Випічка",
                CategoryId = categories[1].Id!, Rating = 4.1, PriceLevel = 1, Phone = "+380446665544",
                Location = new GeoLocation { Coordinates = new[] { 30.5170, 50.4380 }, Description = "Велика Васильківська, біля Палацу спорту" }
            },
            new()
            {
                Name = "Osteria Pinocchio", Address = "вул. Шота Руставелі, 12, Київ", Cuisine = "Італійська",
                CategoryId = categories[3].Id!, Rating = 4.4, PriceLevel = 2, Phone = "+380448887766",
                Location = new GeoLocation { Coordinates = new[] { 30.5290, 50.4420 }, Description = "Район Печерська, тиха вулиця" }
            },
            new()
            {
                Name = "Чайна Лавка", Address = "вул. Рейтарська, 20, Київ", Cuisine = "Чай та солодощі",
                CategoryId = categories[4].Id!, Rating = 4.0, PriceLevel = 1, Phone = "+380441010101",
                Location = new GeoLocation { Coordinates = new[] { 30.5100, 50.4530 }, Description = "Центр міста, біля Золотих воріт" }
            },
        };
        await Restaurants.InsertManyAsync(restaurants);

        var reviews = new List<Review>
        {
            new() { RestaurantId = restaurants[0].Id!, AuthorName = "Олена", Text = "Смачна домашня їжа за доступною ціною!", Rating = 4 },
            new() { RestaurantId = restaurants[0].Id!, AuthorName = "Максим", Text = "Великий вибір страв, швидке обслуговування", Rating = 5 },
            new() { RestaurantId = restaurants[1].Id!, AuthorName = "Андрій", Text = "Найкраща перепічка в місті!", Rating = 5 },
            new() { RestaurantId = restaurants[2].Id!, AuthorName = "Марія", Text = "Чудова атмосфера, дуже смачний плов", Rating = 5 },
            new() { RestaurantId = restaurants[2].Id!, AuthorName = "Ігор", Text = "Автентична кримськотатарська кухня", Rating = 4 },
            new() { RestaurantId = restaurants[3].Id!, AuthorName = "Софія", Text = "Справжня неаполітанська піца!", Rating = 5 },
            new() { RestaurantId = restaurants[4].Id!, AuthorName = "Дмитро", Text = "Стандартний фаст-фуд, нічого особливого", Rating = 3 },
            new() { RestaurantId = restaurants[5].Id!, AuthorName = "Катерина", Text = "Чудова кава, затишне місце", Rating = 4 },
            new() { RestaurantId = restaurants[6].Id!, AuthorName = "Олексій", Text = "Найкращий ресторан української кухні!", Rating = 5 },
            new() { RestaurantId = restaurants[6].Id!, AuthorName = "Наталія", Text = "Вишукана кухня, красиве подання", Rating = 5 },
            new() { RestaurantId = restaurants[6].Id!, AuthorName = "Петро", Text = "Трохи дорого, але варте кожної гривні", Rating = 4 },
            new() { RestaurantId = restaurants[7].Id!, AuthorName = "Тетяна", Text = "Свіжі круасани кожен день", Rating = 4 },
            new() { RestaurantId = restaurants[8].Id!, AuthorName = "Віктор", Text = "Дуже смачна паста та піца", Rating = 4 },
            new() { RestaurantId = restaurants[9].Id!, AuthorName = "Юлія", Text = "Великий вибір чаю, приємна обстановка", Rating = 4 },
        };
        await Reviews.InsertManyAsync(reviews);

        var geoIndex = new BsonDocument("Location", "2dsphere");
        await Restaurants.Indexes.CreateOneAsync(new CreateIndexModel<Restaurant>(geoIndex));

        var textIndex = new BsonDocument
        {
            { "Name", "text" },
            { "Cuisine", "text" },
            { "Address", "text" }
        };
        await Restaurants.Indexes.CreateOneAsync(new CreateIndexModel<Restaurant>(textIndex));
    }

    public async Task<List<Restaurant>> SearchRestaurantsAsync(string? search, string? categoryId, int? minRating, int? priceLevel)
    {
        var fb = Builders<Restaurant>.Filter;
        var filter = fb.Empty;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var regex = new BsonRegularExpression(search, "i");
            filter &= fb.Or(
                fb.Regex(r => r.Name, regex),
                fb.Regex(r => r.Cuisine, regex),
                fb.Regex(r => r.Address, regex)
            );
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
            filter &= fb.Eq(r => r.CategoryId, categoryId);

        if (minRating.HasValue)
            filter &= fb.Gte(r => r.Rating, minRating.Value);

        if (priceLevel.HasValue)
            filter &= fb.Eq(r => r.PriceLevel, priceLevel.Value);

        var restaurants = await Restaurants.Find(filter).SortByDescending(r => r.Rating).ToListAsync();
        await PopulateCategoryNames(restaurants);
        return restaurants;
    }

    public async Task<List<Restaurant>> FindNearbyAsync(double longitude, double latitude, double radiusKm)
    {
        var geoFilter = new BsonDocument("Location", new BsonDocument("$near", new BsonDocument
        {
            { "$geometry", new BsonDocument { { "type", "Point" }, { "coordinates", new BsonArray { longitude, latitude } } } },
            { "$maxDistance", radiusKm * 1000 }
        }));

        var filter = new BsonDocumentFilterDefinition<Restaurant>(geoFilter);
        var restaurants = await Restaurants.Find(filter).Limit(50).ToListAsync();
        await PopulateCategoryNames(restaurants);
        return restaurants;
    }

    public async Task<List<AggregationResult>> GetStatsByCategoryAsync()
    {
        var result = await Restaurants.Aggregate()
            .Group(new BsonDocument
            {
                { "_id", "$CategoryId" },
                { "Count", new BsonDocument("$sum", 1) },
                { "AvgRating", new BsonDocument("$avg", "$Rating") },
                { "AvgPrice", new BsonDocument("$avg", "$PriceLevel") }
            })
            .Lookup("categories", "_id", "_id", "category")
            .Unwind("category")
            .Project(new BsonDocument
            {
                { "_id", 0 },
                { "CategoryName", "$category.Name" },
                { "Count", 1 },
                { "AvgRating", new BsonDocument("$round", new BsonArray { "$AvgRating", 1 }) },
                { "AvgPrice", new BsonDocument("$round", new BsonArray { "$AvgPrice", 1 }) }
            })
            .Sort(new BsonDocument("Count", -1))
            .As<AggregationResult>()
            .ToListAsync();

        return result;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var totalRestaurants = await Restaurants.CountDocumentsAsync(FilterDefinition<Restaurant>.Empty);
        var totalReviews = await Reviews.CountDocumentsAsync(FilterDefinition<Review>.Empty);
        var totalCategories = await Categories.CountDocumentsAsync(FilterDefinition<Category>.Empty);
        var stats = await GetStatsByCategoryAsync();
        var topRated = await Restaurants.Find(FilterDefinition<Restaurant>.Empty)
            .SortByDescending(r => r.Rating)
            .Limit(5)
            .ToListAsync();

        await PopulateCategoryNames(topRated);

        return new DashboardViewModel
        {
            TotalRestaurants = (int)totalRestaurants,
            TotalReviews = (int)totalReviews,
            TotalCategories = (int)totalCategories,
            StatsByCategory = stats,
            TopRated = topRated
        };
    }

    private async Task PopulateCategoryNames(List<Restaurant> restaurants)
    {
        var categoryIds = restaurants.Select(r => r.CategoryId).Distinct().ToList();
        var cats = await Categories.Find(Builders<Category>.Filter.In(c => c.Id, categoryIds)).ToListAsync();
        var catDict = cats.ToDictionary(c => c.Id!, c => c.Name);
        foreach (var r in restaurants)
            r.CategoryName = catDict.GetValueOrDefault(r.CategoryId);
    }
}

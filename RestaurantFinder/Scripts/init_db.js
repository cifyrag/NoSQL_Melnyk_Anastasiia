// MongoDB Init Script - RestaurantFinder
//mongosh --file init_db.js


db = db.getSiblingDB("restaurant_finder")

db.categories.drop()
db.restaurants.drop()
db.reviews.drop()

db.createCollection("categories", {
    validator: {
        $jsonSchema: {
            bsonType: "object",
            required: ["Name"],
            properties: {
                Name: { bsonType: "string", description: "Category name - required" },
                Description: { bsonType: "string", description: "Category description" }
            }
        }
    }
})

db.createCollection("restaurants", {
    validator: {
        $jsonSchema: {
            bsonType: "object",
            required: ["Name", "Address", "Cuisine", "CategoryId"],
            properties: {
                Name: { bsonType: "string" },
                Address: { bsonType: "string" },
                Cuisine: { bsonType: "string" },
                CategoryId: { bsonType: "objectId" },
                Rating: { bsonType: "number", minimum: 0, maximum: 5 },
                PriceLevel: { bsonType: "number", minimum: 1, maximum: 3 },
                Phone: { bsonType: "string" },
                Website: { bsonType: "string" },
                Location: {
                    bsonType: "object",
                    properties: {
                        type: { bsonType: "string" },
                        coordinates: { bsonType: "array" }
                    }
                },
                CreatedAt: { bsonType: "date" },
                UpdatedAt: { bsonType: "date" }
            }
        }
    }
})

db.createCollection("reviews", {
    validator: {
        $jsonSchema: {
            bsonType: "object",
            required: ["RestaurantId", "AuthorName", "Text", "Rating"],
            properties: {
                RestaurantId: { bsonType: "objectId" },
                AuthorName: { bsonType: "string" },
                Text: { bsonType: "string" },
                Rating: { bsonType: "number", minimum: 1, maximum: 5 },
                CreatedAt: { bsonType: "date" }
            }
        }
    }
})

print("Collections created successfully!")


db.restaurants.createIndex({ "Location": "2dsphere" })
db.restaurants.createIndex({ "Name": "text", "Cuisine": "text", "Address": "text" })
db.restaurants.createIndex({ "CategoryId": 1 })
db.restaurants.createIndex({ "Rating": -1 })
db.reviews.createIndex({ "RestaurantId": 1 })

print("Indexes created!")

var cat1 = db.categories.insertOne({ Name: "Ресторан", Description: "Заклад з повноцінним обслуговуванням" })
var cat2 = db.categories.insertOne({ Name: "Кафе", Description: "Невеликий затишний заклад" })
var cat3 = db.categories.insertOne({ Name: "Фаст-фуд", Description: "Заклад швидкого харчування" })
var cat4 = db.categories.insertOne({ Name: "Піцерія", Description: "Спеціалізується на піці" })
var cat5 = db.categories.insertOne({ Name: "Кав'ярня", Description: "Кава та десерти" })

print("Categories inserted!")

var r1 = db.restaurants.insertOne({
    Name: "Пузата Хата",
    Address: "вул. Хрещатик, 15, Київ",
    Cuisine: "Українська",
    CategoryId: cat1.insertedId,
    Rating: 4.2, PriceLevel: 1,
    Phone: "+380441234567",
    Location: { type: "Point", coordinates: [30.5234, 50.4501] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r2 = db.restaurants.insertOne({
    Name: "Київська перепічка",
    Address: "вул. Хрещатик, 3, Київ",
    Cuisine: "Стріт-фуд",
    CategoryId: cat3.insertedId,
    Rating: 4.5, PriceLevel: 1,
    Phone: "+380441112233",
    Location: { type: "Point", coordinates: [30.5215, 50.4488] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r3 = db.restaurants.insertOne({
    Name: "Musafir",
    Address: "вул. Сагайдачного, 29, Київ",
    Cuisine: "Кримськотатарська",
    CategoryId: cat1.insertedId,
    Rating: 4.7, PriceLevel: 2,
    Phone: "+380445556677",
    Website: "https://musafir.com.ua",
    Location: { type: "Point", coordinates: [30.5180, 50.4620] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r4 = db.restaurants.insertOne({
    Name: "Napule",
    Address: "вул. Хорива, 4, Київ",
    Cuisine: "Італійська",
    CategoryId: cat4.insertedId,
    Rating: 4.6, PriceLevel: 2,
    Phone: "+380447778899",
    Location: { type: "Point", coordinates: [30.5160, 50.4650] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r5 = db.restaurants.insertOne({
    Name: "McDonald's",
    Address: "вул. Хрещатик, 19, Київ",
    Cuisine: "Фаст-фуд",
    CategoryId: cat3.insertedId,
    Rating: 3.8, PriceLevel: 1,
    Phone: "+380449998877",
    Location: { type: "Point", coordinates: [30.5250, 50.4510] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r6 = db.restaurants.insertOne({
    Name: "Aroma Kava",
    Address: "вул. Сагайдачного, 10, Київ",
    Cuisine: "Кава та десерти",
    CategoryId: cat5.insertedId,
    Rating: 4.3, PriceLevel: 1,
    Phone: "+380443332211",
    Location: { type: "Point", coordinates: [30.5195, 50.4600] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r7 = db.restaurants.insertOne({
    Name: "Канапа",
    Address: "вул. Андріївський узвіз, 19, Київ",
    Cuisine: "Українська",
    CategoryId: cat1.insertedId,
    Rating: 4.8, PriceLevel: 3,
    Phone: "+380441239876",
    Website: "https://kanapa.com.ua",
    Location: { type: "Point", coordinates: [30.5130, 50.4595] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r8 = db.restaurants.insertOne({
    Name: "Lviv Croissants",
    Address: "вул. Велика Васильківська, 52, Київ",
    Cuisine: "Випічка",
    CategoryId: cat2.insertedId,
    Rating: 4.1, PriceLevel: 1,
    Phone: "+380446665544",
    Location: { type: "Point", coordinates: [30.5170, 50.4380] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r9 = db.restaurants.insertOne({
    Name: "Osteria Pinocchio",
    Address: "вул. Шота Руставелі, 12, Київ",
    Cuisine: "Італійська",
    CategoryId: cat4.insertedId,
    Rating: 4.4, PriceLevel: 2,
    Phone: "+380448887766",
    Location: { type: "Point", coordinates: [30.5290, 50.4420] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

var r10 = db.restaurants.insertOne({
    Name: "Чайна Лавка",
    Address: "вул. Рейтарська, 20, Київ",
    Cuisine: "Чай та солодощі",
    CategoryId: cat5.insertedId,
    Rating: 4.0, PriceLevel: 1,
    Phone: "+380441010101",
    Location: { type: "Point", coordinates: [30.5100, 50.4530] },
    CreatedAt: new Date(), UpdatedAt: new Date()
})

print("Restaurants inserted!")

db.reviews.insertMany([
    { RestaurantId: r1.insertedId, AuthorName: "Олена", Text: "Смачна домашня їжа за доступною ціною!", Rating: 4, CreatedAt: new Date() },
    { RestaurantId: r1.insertedId, AuthorName: "Максим", Text: "Великий вибір страв, швидке обслуговування", Rating: 5, CreatedAt: new Date() },
    { RestaurantId: r2.insertedId, AuthorName: "Андрій", Text: "Найкраща перепічка в місті!", Rating: 5, CreatedAt: new Date() },
    { RestaurantId: r3.insertedId, AuthorName: "Марія", Text: "Чудова атмосфера, дуже смачний плов", Rating: 5, CreatedAt: new Date() },
    { RestaurantId: r3.insertedId, AuthorName: "Ігор", Text: "Автентична кримськотатарська кухня", Rating: 4, CreatedAt: new Date() },
    { RestaurantId: r4.insertedId, AuthorName: "Софія", Text: "Справжня неаполітанська піца!", Rating: 5, CreatedAt: new Date() },
    { RestaurantId: r5.insertedId, AuthorName: "Дмитро", Text: "Стандартний фаст-фуд, нічого особливого", Rating: 3, CreatedAt: new Date() },
    { RestaurantId: r6.insertedId, AuthorName: "Катерина", Text: "Чудова кава, затишне місце", Rating: 4, CreatedAt: new Date() },
    { RestaurantId: r7.insertedId, AuthorName: "Олексій", Text: "Найкращий ресторан української кухні!", Rating: 5, CreatedAt: new Date() },
    { RestaurantId: r7.insertedId, AuthorName: "Наталія", Text: "Вишукана кухня, красиве подання", Rating: 5, CreatedAt: new Date() },
    { RestaurantId: r7.insertedId, AuthorName: "Петро", Text: "Трохи дорого, але варте кожної гривні", Rating: 4, CreatedAt: new Date() },
    { RestaurantId: r8.insertedId, AuthorName: "Тетяна", Text: "Свіжі круасани кожен день", Rating: 4, CreatedAt: new Date() },
    { RestaurantId: r9.insertedId, AuthorName: "Віктор", Text: "Дуже смачна паста та піца", Rating: 4, CreatedAt: new Date() },
    { RestaurantId: r10.insertedId, AuthorName: "Юлія", Text: "Великий вибір чаю, приємна обстановка", Rating: 4, CreatedAt: new Date() }
])

print("Reviews inserted!")


// QUERY EXAMPLES


print("\n--- All restaurants ---")
db.restaurants.find({}, { Name: 1, Cuisine: 1, Rating: 1 }).forEach(printjson)

print("\n--- Ukrainian cuisine ---")
db.restaurants.find({ Cuisine: "Українська" }).forEach(printjson)

print("\n--- Rating >= 4.5 AND Price $$ ---")
db.restaurants.find({ Rating: { $gte: 4.5 }, PriceLevel: 2 }).forEach(printjson)

print("\n--- Search 'кав' in name ---")
db.restaurants.find({ Name: /кав/i }).forEach(printjson)



db.restaurants.updateMany(
    { Rating: { $gte: 4.5 } },
    { $set: { Tags: ["Popular"], UpdatedAt: new Date() } }
)
print("\n--- Updated popular restaurants ---")
db.restaurants.find({ Tags: "Popular" }, { Name: 1, Rating: 1, Tags: 1 }).forEach(printjson)



db.restaurants.updateOne(
    { Name: "Пузата Хата" },
    { $set: { Phone: "+380441234999", UpdatedAt: new Date() } }
)




print("\n--- Restaurants per category (aggregation) ---")
db.restaurants.aggregate([
    { $lookup: { from: "categories", localField: "CategoryId", foreignField: "_id", as: "category" } },
    { $unwind: "$category" },
    { $group: {
        _id: "$category.Name",
        count: { $sum: 1 },
        avgRating: { $avg: "$Rating" },
        avgPrice: { $avg: "$PriceLevel" }
    }},
    { $sort: { count: -1 } }
]).forEach(printjson)




print("\n--- Reviews per restaurant(aggregation) ---")
db.reviews.aggregate([
    { $group: { _id: "$RestaurantId", reviewCount: { $sum: 1 }, avgRating: { $avg: "$Rating" } } },
    { $lookup: { from: "restaurants", localField: "_id", foreignField: "_id", as: "restaurant" } },
    { $unwind: "$restaurant" },
    { $project: { restaurantName: "$restaurant.Name", reviewCount: 1, avgRating: { $round: ["$avgRating", 1] } } },
    { $sort: { reviewCount: -1 } }
]).forEach(printjson)
 
print("\n--- Nearby restaurants (2km from Maidan) ---")
db.restaurants.find({
    Location: {
        $near: {
            $geometry: { type: "Point", coordinates: [30.5234, 50.4501] },
            $maxDistance: 2000
        }
    }
}, { Name: 1, Address: 1, Location: 1 }).forEach(printjson)

// Delete example 
// db.restaurants.deleteOne({ Name: "Test Restaurant" })

print("\n=== Database initialized successfully! ===")

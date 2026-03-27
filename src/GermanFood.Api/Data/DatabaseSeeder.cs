using GermanFood.Shared.Enums;
using GermanFood.Shared.Models;
using Microsoft.Azure.Cosmos;

namespace GermanFood.Api.Data;

/// <summary>
/// Initializes the Azure Cosmos DB database and container if they don't exist,
/// then seeds them with sample German food data for development and demo purposes.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Creates the Cosmos DB database and container if they don't exist,
    /// and populates them with sample deals, dishes, stores, and feedback data.
    /// Only seeds data if the container is empty to prevent duplicates on restart.
    /// </summary>
    /// <param name="client">The Cosmos DB client instance.</param>
    /// <param name="databaseName">Target database name.</param>
    /// <param name="containerName">Target container name.</param>
    public static async Task SeedAsync(CosmosClient client, string databaseName, string containerName)
    {
        // Create database and container if not present
        var dbResponse = await client.CreateDatabaseIfNotExistsAsync(databaseName);
        var database = dbResponse.Database;

        var containerProperties = new ContainerProperties(containerName, "/partitionKey");
        var containerResponse = await database.CreateContainerIfNotExistsAsync(containerProperties);
        var container = containerResponse.Container;

        // Check if already seeded (for deals, stores, feedback)
        var checkQuery = new QueryDefinition("SELECT VALUE COUNT(1) FROM c");
        using var countFeed = container.GetItemQueryIterator<int>(checkQuery);
        var countResult = await countFeed.ReadNextAsync();
        var alreadySeeded = countResult.FirstOrDefault() > 0;

        // Always upsert dishes so new dishes added to the seeder are picked up
        var dishes = GetSeedDishes();
        foreach (var dish in dishes)
            await container.UpsertItemAsync(dish, new PartitionKey(dish.PartitionKey));

        // Always upsert coupons so new coupons added to the seeder are picked up
        var coupons = GetSeedCoupons();
        foreach (var coupon in coupons)
            await container.UpsertItemAsync(coupon, new PartitionKey(coupon.PartitionKey));

        if (alreadySeeded) return;

        // Seed Deals
        var deals = GetSeedDeals();
        foreach (var deal in deals)
            await container.UpsertItemAsync(deal, new PartitionKey(deal.PartitionKey));

        // Seed Stores
        var stores = GetSeedStores();
        foreach (var store in stores)
            await container.UpsertItemAsync(store, new PartitionKey(store.PartitionKey));

        // Seed Feedback
        var feedbacks = GetSeedFeedback();
        foreach (var fb in feedbacks)
            await container.UpsertItemAsync(fb, new PartitionKey(fb.PartitionKey));
    }

    /// <summary>Returns sample deal/offer documents for seeding.</summary>
    private static List<Deal> GetSeedDeals() => new()
    {
        new Deal
        {
            Id = "deal-1",
            Title = "Oktoberfest Combo Special",
            Description = "Celebrate with our signature Bratwurst platter + 2 beers at an unbeatable price!",
            Discount = "25% OFF",
            DiscountPercent = 25,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(30),
            CtaLabel = "Order Now",
            CtaUrl = "/menu",
            ImageUrl = "https://images.unsplash.com/photo-1599487488170-d11ec9c172f0?w=400",
            IsActive = true,
            Badge = "HOT"
        },
        new Deal
        {
            Id = "deal-2",
            Title = "Sunday Schnitzel Family Deal",
            Description = "Bring the whole family — 4 Schnitzels + 4 sides for the price of 3!",
            Discount = "Buy 3 Get 1 Free",
            DiscountPercent = 25,
            ValidFrom = DateTime.UtcNow.AddDays(-2),
            ValidUntil = DateTime.UtcNow.AddDays(14),
            CtaLabel = "View Menu",
            CtaUrl = "/menu",
            ImageUrl = "https://images.unsplash.com/photo-1599921841143-819065a55cc6?w=600",
            IsActive = true,
            Badge = "NEW"
        },
        new Deal
        {
            Id = "deal-3",
            Title = "Black Forest Dessert Week",
            Description = "All sweet desserts 20% off this week — indulge in our Black Forest Cake!",
            Discount = "20% OFF",
            DiscountPercent = 20,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(7),
            CtaLabel = "See Sweets",
            CtaUrl = "/menu",
            ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=600",
            IsActive = true,
            Badge = "LIMITED"
        }
    };

    /// <summary>Returns sample coupon code documents for seeding.</summary>
    private static List<CouponCode> GetSeedCoupons() => new()
    {
        new CouponCode
        {
            Id           = "coupon-1",
            Code         = "OKTOBERFEST25",
            Title        = "Oktoberfest Combo Special",
            Description  = "Get 25% off your entire order — Prost! 🍺",
            DiscountPercent  = 25,
            AllowedCategory  = CouponCategory.All,
            ValidFrom        = DateTime.UtcNow.AddDays(-1),
            ValidUntil       = DateTime.UtcNow.AddDays(30),
            MinimumOrderAmount = 0,
            DealId           = "deal-1",
            IsActive         = true
        },
        new CouponCode
        {
            Id           = "coupon-2",
            Code         = "SCHNITZEL4FAM",
            Title        = "Sunday Schnitzel Family Deal",
            Description  = "25% off all Main Course items — ideal for the whole family!",
            DiscountPercent  = 25,
            AllowedCategory  = CouponCategory.MainCourse,
            ValidFrom        = DateTime.UtcNow.AddDays(-2),
            ValidUntil       = DateTime.UtcNow.AddDays(14),
            MinimumOrderAmount = 20m,
            DealId           = "deal-2",
            IsActive         = true
        },
        new CouponCode
        {
            Id           = "coupon-3",
            Code         = "SWEETWEEK20",
            Title        = "Black Forest Dessert Week",
            Description  = "20% off all Sweet desserts — treat yourself! 🎂",
            DiscountPercent  = 20,
            AllowedCategory  = CouponCategory.Sweet,
            ValidFrom        = DateTime.UtcNow.AddDays(-1),
            ValidUntil       = DateTime.UtcNow.AddDays(7),
            MinimumOrderAmount = 0,
            DealId           = "deal-3",
            IsActive         = true
        },
        new CouponCode
        {
            Id           = "coupon-4",
            Code         = "SOUPDAY10",
            Title        = "Soup of the Day",
            Description  = "10% off all soups — warm up with German classics!",
            DiscountPercent  = 10,
            AllowedCategory  = CouponCategory.Soups,
            ValidFrom        = DateTime.UtcNow.AddDays(-1),
            ValidUntil       = DateTime.UtcNow.AddDays(10),
            MinimumOrderAmount = 0,
            DealId           = null,
            IsActive         = true
        },
        new CouponCode
        {
            Id           = "coupon-5",
            Code         = "BEERTIME15",
            Title        = "Beer O'Clock",
            Description  = "15% off all drinks — cheers! 🍻",
            DiscountPercent  = 15,
            AllowedCategory  = CouponCategory.Drinks,
            ValidFrom        = DateTime.UtcNow.AddDays(-1),
            ValidUntil       = DateTime.UtcNow.AddDays(21),
            MinimumOrderAmount = 5m,
            DealId           = null,
            IsActive         = true
        }
    };

    /// <summary>Returns sample dish documents for seeding.</summary>
    private static List<Dish> GetSeedDishes() => new()
    {
        // === SOUPS ===
        new Dish
        {
            Id = "dish-soup-1",
            PartitionKey = "Soups",
            Category = DishCategory.Soups,
            Name = "Lentil Soup",
            NameGerman = "Linsensuppe",
            Description = "Hearty German lentil soup with bacon, leeks, and a splash of vinegar. A warming winter classic.",
            Price = 7.50m,
            ImageUrl = "https://images.unsplash.com/photo-1547592166-23ac45744acd?w=400",
            Allergens = new List<string> { "Celery" },
            Ingredients = new List<string> { "Red lentils", "Bacon", "Leek", "Carrot", "Vinegar", "Herbs" },
            Rating = 4.5, ReviewCount = 48, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 30, Calories = 320
        },
        new Dish
        {
            Id = "dish-soup-2",
            PartitionKey = "Soups",
            Category = DishCategory.Soups,
            Name = "Liver Dumpling Soup",
            NameGerman = "Leberknödelsuppe",
            Description = "Traditional Bavarian clear beef broth with liver dumplings — a timeless Bavarian starter.",
            Price = 8.90m,
            ImageUrl = "https://images.unsplash.com/photo-1603105037880-880cd4edfb0d?w=400",
            Allergens = new List<string> { "Gluten", "Eggs" },
            Ingredients = new List<string> { "Beef broth", "Liver", "Bread", "Eggs", "Parsley", "Marjoram" },
            Rating = 4.7, ReviewCount = 62, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 25, Calories = 280
        },
        // === MAIN COURSE ===
        new Dish
        {
            Id = "dish-main-1",
            PartitionKey = "MainCourse",
            Category = DishCategory.MainCourse,
            Name = "Wiener Schnitzel",
            NameGerman = "Wiener Schnitzel",
            Description = "Golden-fried breaded veal cutlet served with lemon wedge, parsley potatoes, and lingonberry jam.",
            Price = 18.90m,
            ImageUrl = "https://images.unsplash.com/photo-1599921841143-819065a55cc6?w=400",
            Allergens = new List<string> { "Gluten", "Eggs", "Dairy" },
            Ingredients = new List<string> { "Veal", "Breadcrumbs", "Eggs", "Flour", "Lemon", "Potatoes" },
            Rating = 4.8, ReviewCount = 156, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 20, Calories = 680
        },
        new Dish
        {
            Id = "dish-main-2",
            PartitionKey = "MainCourse",
            Category = DishCategory.MainCourse,
            Name = "Braised Beef Roast",
            NameGerman = "Sauerbraten",
            Description = "Slow-marinated pot roast in a rich sweet-sour sauce with red cabbage and potato dumplings.",
            Price = 21.50m,
            ImageUrl = "https://images.unsplash.com/photo-1544025162-d76694265947?w=400",
            Allergens = new List<string> { "Gluten" },
            Ingredients = new List<string> { "Beef", "Red wine", "Vinegar", "Cloves", "Red cabbage", "Potato dumplings" },
            Rating = 4.9, ReviewCount = 203, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 45, Calories = 750
        },
        new Dish
        {
            Id = "dish-main-3",
            PartitionKey = "MainCourse",
            Category = DishCategory.MainCourse,
            Name = "Grilled Pork Knuckle",
            NameGerman = "Schweinshaxe",
            Description = "Slow-roasted pork knuckle with crispy crackling, served with sauerkraut and dark bread.",
            Price = 24.00m,
            ImageUrl = "https://images.unsplash.com/photo-1432139509613-5c4255815697?w=400",
            Allergens = new List<string> { "Gluten" },
            Ingredients = new List<string> { "Pork knuckle", "Sauerkraut", "Dark bread", "Mustard", "Beer" },
            Rating = 4.7, ReviewCount = 178, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 90, Calories = 950
        },
        new Dish
        {
            Id = "dish-main-4",
            PartitionKey = "MainCourse",
            Category = DishCategory.MainCourse,
            Name = "Bratwurst with Sauerkraut",
            NameGerman = "Bratwurst mit Sauerkraut",
            Description = "Juicy grilled Nuremberg sausages served with tangy sauerkraut and mustard on the side.",
            Price = 13.50m,
            ImageUrl = "https://images.unsplash.com/photo-1599487488170-d11ec9c172f0?w=400",
            Allergens = new List<string> { "Gluten" },
            Ingredients = new List<string> { "Pork sausage", "Sauerkraut", "Mustard", "Bread roll" },
            Rating = 4.6, ReviewCount = 134, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 15, Calories = 520
        },
        // === SWEET ===
        new Dish
        {
            Id = "dish-sweet-1",
            PartitionKey = "Sweet",
            Category = DishCategory.Sweet,
            Name = "Black Forest Cake",
            NameGerman = "Schwarzwälder Kirschtorte",
            Description = "Classic layered chocolate cake with Kirsch-soaked cherries, whipped cream, and chocolate shavings.",
            Price = 6.50m,
            ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=400",
            Allergens = new List<string> { "Gluten", "Dairy", "Eggs" },
            Ingredients = new List<string> { "Chocolate sponge", "Cherries", "Kirsch", "Whipped cream" },
            Rating = 4.9, ReviewCount = 245, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 10, Calories = 420
        },
        new Dish
        {
            Id = "dish-sweet-2",
            PartitionKey = "Sweet",
            Category = DishCategory.Sweet,
            Name = "Apple Strudel",
            NameGerman = "Apfelstrudel",
            Description = "Flaky pastry filled with cinnamon apples and raisins, served warm with vanilla sauce.",
            Price = 5.90m,
            ImageUrl = "https://images.unsplash.com/photo-1586985289688-ca3cf47d3e6e?w=400",
            Allergens = new List<string> { "Gluten", "Dairy", "Eggs" },
            Ingredients = new List<string> { "Puff pastry", "Apples", "Cinnamon", "Raisins", "Vanilla sauce" },
            Rating = 4.8, ReviewCount = 189, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 10, Calories = 380
        },
        // === DRINKS ===
        new Dish
        {
            Id = "dish-drink-1",
            PartitionKey = "Drinks",
            Category = DishCategory.Drinks,
            Name = "Bavarian Wheat Beer",
            NameGerman = "Weißbier",
            Description = "Refreshing unfiltered Bavarian wheat beer with hints of banana and clove. Served in a classic 0.5L Masskrug.",
            Price = 4.50m,
            ImageUrl = "https://images.unsplash.com/photo-1608270586620-248524c67de9?w=400",
            Allergens = new List<string> { "Gluten" },
            Ingredients = new List<string> { "Wheat", "Yeast", "Hops", "Water" },
            Rating = 4.7, ReviewCount = 312, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 2, Calories = 180
        },
        new Dish
        {
            Id = "dish-drink-2",
            PartitionKey = "Drinks",
            Category = DishCategory.Drinks,
            Name = "Apple Spritzer",
            NameGerman = "Apfelschorle",
            Description = "Refreshing mix of naturally cloudy apple juice and sparkling mineral water — Germany's favourite soft drink.",
            Price = 3.00m,
            ImageUrl = "https://images.unsplash.com/photo-1621263764928-df1444c5e859?w=400",
            Allergens = new List<string>(),
            Ingredients = new List<string> { "Apple juice", "Sparkling water" },
            Rating = 4.4, ReviewCount = 98, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 1, Calories = 90
        },
        // === ADDITIONAL SOUPS ===
        new Dish
        {
            Id = "dish-soup-3",
            PartitionKey = "Soups",
            Category = DishCategory.Soups,
            Name = "Potato Soup",
            NameGerman = "Kartoffelsuppe",
            Description = "Creamy German potato soup with crispy bacon lardons, chives, and a swirl of sour cream.",
            Price = 7.00m,
            ImageUrl = "https://images.unsplash.com/photo-1476718406336-bb5a9690ee2a?w=400",
            Allergens = new List<string> { "Dairy", "Celery" },
            Ingredients = new List<string> { "Potatoes", "Bacon", "Leek", "Sour cream", "Chives", "Chicken stock" },
            Rating = 4.6, ReviewCount = 74, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 25, Calories = 290
        },
        new Dish
        {
            Id = "dish-soup-4",
            PartitionKey = "Soups",
            Category = DishCategory.Soups,
            Name = "Goulash Soup",
            NameGerman = "Gulaschsuppe",
            Description = "Rich, paprika-spiced beef goulash soup with bell peppers and onions — hearty and deeply flavourful.",
            Price = 9.50m,
            ImageUrl = "https://images.unsplash.com/photo-1547592180-85f173990554?w=400",
            Allergens = new List<string> { "Celery" },
            Ingredients = new List<string> { "Beef chuck", "Red peppers", "Onions", "Paprika", "Tomato paste", "Caraway" },
            Rating = 4.8, ReviewCount = 91, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 35, Calories = 360
        },
        // === ADDITIONAL MAIN COURSE ===
        new Dish
        {
            Id = "dish-main-5",
            PartitionKey = "MainCourse",
            Category = DishCategory.MainCourse,
            Name = "Flammkuchen",
            NameGerman = "Flammkuchen",
            Description = "Alsatian-style thin-crust tart topped with crème fraîche, caramelised onions, and smoked bacon.",
            Price = 12.90m,
            ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=400",
            Allergens = new List<string> { "Gluten", "Dairy" },
            Ingredients = new List<string> { "Thin dough", "Crème fraîche", "Onions", "Smoked bacon", "Chives" },
            Rating = 4.5, ReviewCount = 112, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 20, Calories = 540
        },
        new Dish
        {
            Id = "dish-main-6",
            PartitionKey = "MainCourse",
            Category = DishCategory.MainCourse,
            Name = "Beef Rouladen",
            NameGerman = "Rinderrouladen",
            Description = "Thin slices of beef rolled with mustard, onions, pickles and bacon, braised in a rich red wine gravy.",
            Price = 22.50m,
            ImageUrl = "https://images.unsplash.com/photo-1529042410759-befb1204b468?w=400",
            Allergens = new List<string> { "Gluten", "Mustard" },
            Ingredients = new List<string> { "Beef slices", "Mustard", "Pickles", "Bacon", "Onions", "Red wine", "Mashed potato" },
            Rating = 4.9, ReviewCount = 87, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 60, Calories = 720
        },
        // === ADDITIONAL SWEET ===
        new Dish
        {
            Id = "dish-sweet-3",
            PartitionKey = "Sweet",
            Category = DishCategory.Sweet,
            Name = "Bavarian Cream",
            NameGerman = "Bayerische Creme",
            Description = "Silky chilled vanilla custard set with gelatine, served with a fresh berry coulis and wafer.",
            Price = 6.00m,
            ImageUrl = "https://images.unsplash.com/photo-1488477181946-6428a0291777?w=400",
            Allergens = new List<string> { "Dairy", "Eggs", "Gluten" },
            Ingredients = new List<string> { "Cream", "Egg yolks", "Vanilla", "Gelatine", "Mixed berries" },
            Rating = 4.7, ReviewCount = 63, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 5, Calories = 310
        },
        new Dish
        {
            Id = "dish-sweet-4",
            PartitionKey = "Sweet",
            Category = DishCategory.Sweet,
            Name = "Kaiserschmarrn",
            NameGerman = "Kaiserschmarrn",
            Description = "Fluffy shredded caramelised pancake dusted with icing sugar, served with warm plum compote.",
            Price = 7.50m,
            ImageUrl = "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=400",
            Allergens = new List<string> { "Gluten", "Dairy", "Eggs" },
            Ingredients = new List<string> { "Flour", "Eggs", "Milk", "Butter", "Raisins", "Icing sugar", "Plum compote" },
            Rating = 4.8, ReviewCount = 119, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 15, Calories = 450
        },
        // === ADDITIONAL DRINKS ===
        new Dish
        {
            Id = "dish-drink-3",
            PartitionKey = "Drinks",
            Category = DishCategory.Drinks,
            Name = "Glühwein",
            NameGerman = "Glühwein",
            Description = "Warm spiced red wine with cinnamon, cloves, star anise, and orange peel — a classic German Christmas market staple.",
            Price = 4.90m,
            ImageUrl = "https://images.unsplash.com/photo-1544145945-f90425340c7e?w=400",
            Allergens = new List<string>(),
            Ingredients = new List<string> { "Red wine", "Cinnamon", "Cloves", "Star anise", "Orange", "Sugar" },
            Rating = 4.8, ReviewCount = 143, IsAvailable = true, IsFeatured = true,
            PrepTimeMinutes = 5, Calories = 160
        },
        new Dish
        {
            Id = "dish-drink-4",
            PartitionKey = "Drinks",
            Category = DishCategory.Drinks,
            Name = "Dark Lager",
            NameGerman = "Schwarzbier",
            Description = "Smooth, malty dark lager with hints of roasted chocolate and coffee. Served chilled in a 0.5L glass.",
            Price = 4.50m,
            ImageUrl = "https://images.unsplash.com/photo-1535958636474-b021ee887b13?w=400",
            Allergens = new List<string> { "Gluten" },
            Ingredients = new List<string> { "Dark malt", "Hops", "Yeast", "Water" },
            Rating = 4.6, ReviewCount = 88, IsAvailable = true, IsFeatured = false,
            PrepTimeMinutes = 2, Calories = 195
        }
    };

    /// <summary>Returns sample store documents for seeding.</summary>
    private static List<Store> GetSeedStores() => new()
    {
        new Store
        {
            Id = "store-berlin-1",
            PartitionKey = "Berlin",
            Name = "Zum Goldenen Bären",
            Address = "Unter den Linden 12",
            City = "Berlin",
            Pincode = "10117",
            Phone = "+49 30 1234 5678",
            Timings = "Mon–Fri: 11:00–23:00 | Sat–Sun: 10:00–24:00",
            Latitude = 52.5170, Longitude = 13.3888,
            ImageUrl = "https://images.unsplash.com/photo-1514190051997-0f6f39ca5cde?w=400"
        },
        new Store
        {
            Id = "store-munich-1",
            PartitionKey = "Munich",
            Name = "Hofbräuhaus München",
            Address = "Platzl 9",
            City = "Munich",
            Pincode = "80331",
            Phone = "+49 89 2901 3610",
            Timings = "Daily: 09:00–23:30",
            Latitude = 48.1375, Longitude = 11.5798,
            ImageUrl = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?w=400"
        },
        new Store
        {
            Id = "store-hamburg-1",
            PartitionKey = "Hamburg",
            Name = "Alte Seemannskneipe",
            Address = "Reeperbahn 45",
            City = "Hamburg",
            Pincode = "20359",
            Phone = "+49 40 9876 5432",
            Timings = "Mon–Thu: 12:00–22:00 | Fri–Sun: 12:00–23:00",
            Latitude = 53.5496, Longitude = 9.9640,
            ImageUrl = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?w=400"
        },
        new Store
        {
            Id = "store-frankfurt-1",
            PartitionKey = "Frankfurt",
            Name = "Zum Gemalten Haus",
            Address = "Schweizer Straße 67",
            City = "Frankfurt",
            Pincode = "60594",
            Phone = "+49 69 614559",
            Timings = "Tue–Sun: 11:00–22:00 | Mon: Closed",
            Latitude = 50.0986, Longitude = 8.6863,
            ImageUrl = "https://images.unsplash.com/photo-1544148103-0773bf10d330?w=400"
        }
    };

    /// <summary>Returns sample feedback documents for seeding.</summary>
    private static List<Feedback> GetSeedFeedback() => new()
    {
        new Feedback
        {
            Id = "fb-1",
            CustomerName = "Thomas Müller",
            Email = "thomas.mueller@example.com",
            Rating = 5,
            Category = "Food Quality",
            Message = "The Sauerbraten was absolutely phenomenal! Tender, perfectly seasoned and the dumplings were fluffy. Will definitely be back.",
            SubmittedAt = DateTime.UtcNow.AddDays(-5),
            IsPublished = true
        },
        new Feedback
        {
            Id = "fb-2",
            CustomerName = "Anna Schmidt",
            Email = "anna.s@gmail.com",
            Rating = 4,
            Category = "Service",
            Message = "Excellent service and the Wiener Schnitzel was crispy and golden. Only minor comment — the wait was a bit long on Saturday.",
            SubmittedAt = DateTime.UtcNow.AddDays(-3),
            IsPublished = true
        },
        new Feedback
        {
            Id = "fb-3",
            CustomerName = "James O'Brien",
            Email = "james.obrien@outlook.com",
            Rating = 5,
            Category = "Ambiance",
            Message = "Felt like I was transported straight to Bavaria! The Oktoberfest décor, live accordion music, and the Weißbier — perfect evening.",
            SubmittedAt = DateTime.UtcNow.AddDays(-1),
            IsPublished = true
        }
    };
}

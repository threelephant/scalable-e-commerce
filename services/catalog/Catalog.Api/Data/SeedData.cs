using Catalog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(CatalogDbContext context)
    {
        // Check if data already exists
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        // Create categories
        var categories = CreateCategories();
        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        // Create products
        var products = CreateProducts(categories);
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }

    private static List<Category> CreateCategories()
    {
        return new List<Category>
        {
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111101"), Name = "Electronics", Slug = "electronics" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111102"), Name = "Clothing", Slug = "clothing" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111103"), Name = "Home & Garden", Slug = "home-garden" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111104"), Name = "Sports & Outdoors", Slug = "sports-outdoors" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111105"), Name = "Books", Slug = "books" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111106"), Name = "Toys & Games", Slug = "toys-games" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111107"), Name = "Beauty & Health", Slug = "beauty-health" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111108"), Name = "Automotive", Slug = "automotive" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111109"), Name = "Food & Beverages", Slug = "food-beverages" },
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111110"), Name = "Office Supplies", Slug = "office-supplies" }
        };
    }

    private static List<Product> CreateProducts(List<Category> categories)
    {
        var electronics = categories[0].Id;
        var clothing = categories[1].Id;
        var homeGarden = categories[2].Id;
        var sports = categories[3].Id;
        var books = categories[4].Id;
        var toys = categories[5].Id;
        var beauty = categories[6].Id;
        var automotive = categories[7].Id;
        var food = categories[8].Id;
        var office = categories[9].Id;

        return new List<Product>
        {
            // Electronics (10 products)
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-001", Name = "Wireless Bluetooth Headphones", Description = "Premium noise-canceling headphones with 30-hour battery life and crystal clear audio.", Price = 149.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-002", Name = "4K Ultra HD Smart TV 55\"", Description = "Stunning 4K resolution with HDR support and built-in streaming apps.", Price = 599.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1593359677879-a4bb92f829d1?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-003", Name = "Portable Power Bank 20000mAh", Description = "High-capacity portable charger with fast charging support for all devices.", Price = 39.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1609091839311-d5365f9ff1c5?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-004", Name = "Wireless Gaming Mouse", Description = "Ergonomic design with RGB lighting and 16000 DPI precision sensor.", Price = 79.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-005", Name = "Mechanical Keyboard RGB", Description = "Cherry MX switches with customizable RGB backlighting and media controls.", Price = 129.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1511467687858-23d96c32e4ae?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-006", Name = "Smartwatch Pro", Description = "Advanced fitness tracking, GPS, and cellular connectivity.", Price = 349.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-007", Name = "Wireless Earbuds", Description = "True wireless earbuds with active noise cancellation and water resistance.", Price = 199.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1590658268037-6bf12165a8df?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-008", Name = "Tablet 10.5\" Display", Description = "Powerful tablet with stunning display and all-day battery life.", Price = 449.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-009", Name = "USB-C Hub 7-in-1", Description = "Multi-port adapter with HDMI, USB-A, SD card reader, and ethernet.", Price = 49.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1625723044792-44de16ccb4e9?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "ELEC-010", Name = "Smart Home Speaker", Description = "Voice-controlled speaker with premium sound and smart home integration.", Price = 99.99m, CategoryId = electronics, ImageUrl = "https://images.unsplash.com/photo-1543512214-318c7553f230?w=400" },

            // Clothing (8 products)
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-001", Name = "Classic Denim Jacket", Description = "Timeless denim jacket with modern fit and durable construction.", Price = 89.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1576995853123-5a10305d93c0?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-002", Name = "Premium Cotton T-Shirt", Description = "Soft, breathable cotton t-shirt available in multiple colors.", Price = 29.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-003", Name = "Athletic Running Shoes", Description = "Lightweight running shoes with responsive cushioning and support.", Price = 129.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-004", Name = "Wool Winter Coat", Description = "Warm wool blend coat perfect for cold weather.", Price = 199.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1539533018447-63fcce2678e3?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-005", Name = "Slim Fit Chinos", Description = "Versatile chinos with comfortable stretch fabric.", Price = 59.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-006", Name = "Leather Belt", Description = "Genuine leather belt with classic buckle design.", Price = 45.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-007", Name = "Cashmere Sweater", Description = "Luxuriously soft cashmere sweater for ultimate comfort.", Price = 149.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "CLTH-008", Name = "Canvas Sneakers", Description = "Classic canvas sneakers with vulcanized rubber sole.", Price = 54.99m, CategoryId = clothing, ImageUrl = "https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?w=400" },

            // Home & Garden (7 products)
            new Product { Id = Guid.NewGuid(), Sku = "HOME-001", Name = "Ceramic Plant Pot Set", Description = "Set of 3 minimalist ceramic pots with drainage holes.", Price = 34.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1485955900006-10f4d324d411?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "HOME-002", Name = "LED Desk Lamp", Description = "Adjustable LED lamp with multiple brightness levels and USB charging.", Price = 44.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "HOME-003", Name = "Memory Foam Pillow", Description = "Ergonomic memory foam pillow for optimal sleep support.", Price = 49.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1584100936595-c0654b55a2e2?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "HOME-004", Name = "Stainless Steel Cookware Set", Description = "Professional-grade 10-piece cookware set with tri-ply construction.", Price = 299.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "HOME-005", Name = "Robot Vacuum Cleaner", Description = "Smart robot vacuum with mapping technology and app control.", Price = 349.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "HOME-006", Name = "Cotton Bed Sheet Set", Description = "400 thread count Egyptian cotton sheets, queen size.", Price = 79.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "HOME-007", Name = "Air Purifier HEPA", Description = "True HEPA air purifier for rooms up to 500 sq ft.", Price = 179.99m, CategoryId = homeGarden, ImageUrl = "https://images.unsplash.com/photo-1585771724684-38269d6639fd?w=400" },

            // Sports & Outdoors (6 products)
            new Product { Id = Guid.NewGuid(), Sku = "SPRT-001", Name = "Yoga Mat Premium", Description = "Extra thick non-slip yoga mat with carrying strap.", Price = 39.99m, CategoryId = sports, ImageUrl = "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "SPRT-002", Name = "Adjustable Dumbbell Set", Description = "Space-saving adjustable dumbbells from 5-52.5 lbs.", Price = 299.99m, CategoryId = sports, ImageUrl = "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "SPRT-003", Name = "Camping Tent 4-Person", Description = "Waterproof dome tent with easy setup and ventilation.", Price = 149.99m, CategoryId = sports, ImageUrl = "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "SPRT-004", Name = "Mountain Bike Helmet", Description = "Lightweight helmet with MIPS protection technology.", Price = 89.99m, CategoryId = sports, ImageUrl = "https://images.unsplash.com/photo-1557803175-2f8c4c1e4e2e?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "SPRT-005", Name = "Resistance Bands Set", Description = "5-level resistance bands with handles and door anchor.", Price = 24.99m, CategoryId = sports, ImageUrl = "https://images.unsplash.com/photo-1598289431512-b97b0917affc?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "SPRT-006", Name = "Insulated Water Bottle", Description = "32oz stainless steel bottle keeps drinks cold 24 hours.", Price = 29.99m, CategoryId = sports, ImageUrl = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=400" },

            // Books (5 products)
            new Product { Id = Guid.NewGuid(), Sku = "BOOK-001", Name = "The Art of Programming", Description = "Comprehensive guide to software development best practices.", Price = 49.99m, CategoryId = books, ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BOOK-002", Name = "Mindful Leadership", Description = "Transform your leadership style with mindfulness techniques.", Price = 24.99m, CategoryId = books, ImageUrl = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BOOK-003", Name = "World History Encyclopedia", Description = "Illustrated encyclopedia covering 5000 years of human history.", Price = 59.99m, CategoryId = books, ImageUrl = "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BOOK-004", Name = "Cooking Masterclass", Description = "Learn professional cooking techniques from world-renowned chefs.", Price = 34.99m, CategoryId = books, ImageUrl = "https://images.unsplash.com/photo-1490633874781-1c63cc424610?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BOOK-005", Name = "Science Fiction Anthology", Description = "Collection of award-winning science fiction short stories.", Price = 19.99m, CategoryId = books, ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400" },

            // Toys & Games (4 products)
            new Product { Id = Guid.NewGuid(), Sku = "TOYS-001", Name = "Building Blocks 500pc", Description = "Creative building set compatible with major brands.", Price = 44.99m, CategoryId = toys, ImageUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "TOYS-002", Name = "Strategy Board Game", Description = "Award-winning strategy game for 2-4 players.", Price = 39.99m, CategoryId = toys, ImageUrl = "https://images.unsplash.com/photo-1611891487122-207579d67d98?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "TOYS-003", Name = "RC Racing Car", Description = "High-speed remote control car with rechargeable battery.", Price = 59.99m, CategoryId = toys, ImageUrl = "https://images.unsplash.com/photo-1594787318286-3d835c1d207f?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "TOYS-004", Name = "Puzzle 1000 Pieces", Description = "Challenging jigsaw puzzle featuring famous artwork.", Price = 19.99m, CategoryId = toys, ImageUrl = "https://images.unsplash.com/photo-1494059980473-813e73ee784b?w=400" },

            // Beauty & Health (4 products)
            new Product { Id = Guid.NewGuid(), Sku = "BEAU-001", Name = "Vitamin C Serum", Description = "Brightening serum with 20% vitamin C and hyaluronic acid.", Price = 34.99m, CategoryId = beauty, ImageUrl = "https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BEAU-002", Name = "Electric Toothbrush", Description = "Sonic toothbrush with 5 cleaning modes and timer.", Price = 79.99m, CategoryId = beauty, ImageUrl = "https://images.unsplash.com/photo-1559467278-020d60004169?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BEAU-003", Name = "Aromatherapy Diffuser", Description = "Ultrasonic essential oil diffuser with color-changing lights.", Price = 29.99m, CategoryId = beauty, ImageUrl = "https://images.unsplash.com/photo-1608571423902-eed4a5ad8108?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "BEAU-004", Name = "Hair Dryer Professional", Description = "Ionic hair dryer with multiple heat and speed settings.", Price = 89.99m, CategoryId = beauty, ImageUrl = "https://images.unsplash.com/photo-1522338140262-f46f5913618a?w=400" },

            // Automotive (3 products)
            new Product { Id = Guid.NewGuid(), Sku = "AUTO-001", Name = "Dash Cam 4K", Description = "4K dash camera with night vision and GPS tracking.", Price = 129.99m, CategoryId = automotive, ImageUrl = "https://images.unsplash.com/photo-1617469767053-d3b523a0b982?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "AUTO-002", Name = "Car Phone Mount", Description = "Magnetic phone mount with 360-degree rotation.", Price = 19.99m, CategoryId = automotive, ImageUrl = "https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "AUTO-003", Name = "Tire Inflator Portable", Description = "Cordless tire inflator with digital pressure gauge.", Price = 49.99m, CategoryId = automotive, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=400" },

            // Office Supplies (3 products)
            new Product { Id = Guid.NewGuid(), Sku = "OFFC-001", Name = "Ergonomic Office Chair", Description = "Adjustable office chair with lumbar support and breathable mesh.", Price = 249.99m, CategoryId = office, ImageUrl = "https://images.unsplash.com/photo-1580480055273-228ff5388ef8?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "OFFC-002", Name = "Standing Desk Converter", Description = "Adjustable desk converter for sit-stand working.", Price = 179.99m, CategoryId = office, ImageUrl = "https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=400" },
            new Product { Id = Guid.NewGuid(), Sku = "OFFC-003", Name = "Wireless Presenter Remote", Description = "Bluetooth presentation clicker with laser pointer.", Price = 29.99m, CategoryId = office, ImageUrl = "https://images.unsplash.com/photo-1516321318423-f06f85e504b3?w=400" }
        };
    }
}

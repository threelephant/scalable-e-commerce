using Catalog.Api.Data;
using Catalog.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories").WithTags("Categories");

        // GET /categories - List all categories with product counts
        group.MapGet("/", async (CatalogDbContext db) =>
        {
            var categories = await db.Categories
                .Include(c => c.Products.Where(p => p.Active))
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto(
                    c.Id,
                    c.Name,
                    c.Slug,
                    c.ParentId,
                    c.Products.Count(p => p.Active)
                ))
                .ToListAsync();

            return Results.Ok(categories);
        })
        .WithName("GetCategories")
        .WithDescription("Get all categories with product counts");

        // GET /categories/tree - Get categories as hierarchical tree
        group.MapGet("/tree", async (CatalogDbContext db) =>
        {
            var categories = await db.Categories
                .Include(c => c.Children)
                .Where(c => c.ParentId == null)
                .ToListAsync();

            var tree = categories.Select(c => BuildCategoryTree(c)).ToList();

            return Results.Ok(tree);
        })
        .WithName("GetCategoryTree")
        .WithDescription("Get categories as a hierarchical tree");

        // GET /categories/{id} - Get category by ID
        group.MapGet("/{id:guid}", async (Guid id, CatalogDbContext db) =>
        {
            var category = await db.Categories
                .Include(c => c.Products.Where(p => p.Active))
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto(
                    c.Id,
                    c.Name,
                    c.Slug,
                    c.ParentId,
                    c.Products.Count(p => p.Active)
                ))
                .FirstOrDefaultAsync();

            return category is null
                ? Results.NotFound(new { error = "Category not found" })
                : Results.Ok(category);
        })
        .WithName("GetCategoryById")
        .WithDescription("Get a single category by ID");

        // GET /categories/{id}/products - Get products in category
        group.MapGet("/{id:guid}/products", async (
            Guid id,
            CatalogDbContext db,
            int page = 1,
            int pageSize = 20,
            string sort = "newest") =>
        {
            // Check if category exists
            var categoryExists = await db.Categories.AnyAsync(c => c.Id == id);
            if (!categoryExists)
            {
                return Results.NotFound(new { error = "Category not found" });
            }

            // Validate pagination
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var productsQuery = db.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == id && p.Active);

            // Apply sorting
            productsQuery = sort.ToLower() switch
            {
                "price_asc" => productsQuery.OrderBy(p => p.Price),
                "price_desc" => productsQuery.OrderByDescending(p => p.Price),
                "name" => productsQuery.OrderBy(p => p.Name),
                _ => productsQuery.OrderByDescending(p => p.CreatedAt)
            };

            var totalItems = await productsQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var products = await productsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto(
                    p.Id,
                    p.Sku,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.Currency,
                    p.CategoryId,
                    p.Category != null ? p.Category.Name : null,
                    p.ImageUrl,
                    p.CreatedAt
                ))
                .ToListAsync();

            return Results.Ok(new ProductListResponse(
                products,
                page,
                pageSize,
                totalItems,
                totalPages
            ));
        })
        .WithName("GetProductsByCategory")
        .WithDescription("Get paginated products in a specific category");
    }

    private static CategoryTreeDto BuildCategoryTree(Models.Category category)
    {
        return new CategoryTreeDto(
            category.Id,
            category.Name,
            category.Slug,
            category.Children.Select(c => BuildCategoryTree(c)).ToList()
        );
    }
}

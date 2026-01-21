using Catalog.Api.Data;
using Catalog.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products").WithTags("Products");

        // GET /products - List products with filtering and pagination
        group.MapGet("/", async (
            CatalogDbContext db,
            string? query,
            Guid? category,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1,
            int pageSize = 20,
            string sort = "newest") =>
        {
            // Validate pagination
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var productsQuery = db.Products
                .Include(p => p.Category)
                .Where(p => p.Active)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(query))
            {
                var searchTerm = query.ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchTerm)));
            }

            if (category.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == category.Value);
            }

            if (minPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);
            }

            // Apply sorting
            productsQuery = sort.ToLower() switch
            {
                "price_asc" => productsQuery.OrderBy(p => p.Price),
                "price_desc" => productsQuery.OrderByDescending(p => p.Price),
                "name" => productsQuery.OrderBy(p => p.Name),
                _ => productsQuery.OrderByDescending(p => p.CreatedAt)
            };

            // Get total count
            var totalItems = await productsQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Apply pagination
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
        .WithName("GetProducts")
        .WithDescription("Get paginated list of products with optional filtering");

        // GET /products/{id} - Get product by ID
        group.MapGet("/{id:guid}", async (Guid id, CatalogDbContext db) =>
        {
            var product = await db.Products
                .Include(p => p.Category)
                .Where(p => p.Id == id && p.Active)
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
                .FirstOrDefaultAsync();

            return product is null
                ? Results.NotFound(new { error = "Product not found" })
                : Results.Ok(product);
        })
        .WithName("GetProductById")
        .WithDescription("Get a single product by ID");

        // GET /products/sku/{sku} - Get product by SKU
        group.MapGet("/sku/{sku}", async (string sku, CatalogDbContext db) =>
        {
            var product = await db.Products
                .Include(p => p.Category)
                .Where(p => p.Sku == sku && p.Active)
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
                .FirstOrDefaultAsync();

            return product is null
                ? Results.NotFound(new { error = $"Product with SKU '{sku}' not found" })
                : Results.Ok(product);
        })
        .WithName("GetProductBySku")
        .WithDescription("Get a single product by SKU");
    }
}

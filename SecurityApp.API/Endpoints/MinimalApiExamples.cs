using SecurityApp.API.Extensions;
using SecurityApp.API.Middleware;

namespace SecurityApp.API.Endpoints;

public static class MinimalApiExamples
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var products = app.MapGroup("/api/minimal-products")
            .WithTags("Minimal API Products");

        // Public endpoint - API Key gerektirmez
        products.MapGet("/public", () =>
            {
                return Results.Ok(new
                {
                    message = "Minimal API - Herkese açık endpoint",
                    products = new[]
                    {
                        new { id = 1, name = "Public Product 1", price = 10.99 },
                        new { id = 2, name = "Public Product 2", price = 20.99 }
                    }
                });
            })
            .WithName("GetPublicProductsMinimal");

        // Protected endpoint - RequireApiKey attribute ile
        products.MapGet("/protected", [RequireApiKey]() =>
            {
                return Results.Ok(new
                {
                    message = "Minimal API - API Key ile korunan endpoint",
                    products = new[]
                    {
                        new { id = 1, name = "Premium Product 1", price = 99.99 },
                        new { id = 2, name = "Premium Product 2", price = 199.99 }
                    }
                });
            })
            .WithName("GetProtectedProductsMinimal");

        // POST endpoint - RequireApiKey attribute ile
        products.MapPost("/protected", [RequireApiKey](CreateProductDto dto) =>
            {
                return Results.Ok(new
                {
                    message = "Ürün başarıyla oluşturuldu",
                    product = new { id = 100, name = dto.Name, price = dto.Price }
                });
            })
            .WithName("CreateProductMinimal");

        // Admin endpoint - RequireApiKey attribute ile
        products.MapGet("/admin", [RequireApiKey]() =>
            {
                return Results.Ok(new
                {
                    message = "Minimal API - Admin korumalı endpoint",
                    statistics = new
                    {
                        totalProducts = 150,
                        totalRevenue = 45000.50,
                        activeUsers = 320
                    }
                });
            })
            .WithName("GetAdminStatsMinimal");

        // Alternatif: WithMetadata kullanımı
        products.MapGet("/alternative-protected", () =>
            {
                return Results.Ok(new
                {
                    message = "WithMetadata ile korunan endpoint"
                });
            })
            .WithMetadata(new RequireApiKeyAttribute())
            .WithName("AlternativeProtected");

        // Grup seviyesinde koruma örneği
        var protectedGroup = app.MapGroup("/api/minimal-secure")
            .RequireApiKey() // Extension method ile tüm grup korunur
            .WithTags("Protected Minimal API");

        protectedGroup.MapGet("/users", () =>
            {
                return Results.Ok(new
                {
                    users = new[]
                    {
                        new { id = 1, name = "Ali Veli", email = "ali@test.com" },
                        new { id = 2, name = "Ayşe Yılmaz", email = "ayse@test.com" }
                    }
                });
            })
            .WithName("GetSecureUsers");

        protectedGroup.MapGet("/orders", () =>
            {
                return Results.Ok(new
                {
                    orders = new[]
                    {
                        new { id = 1, total = 150.50, status = "Completed" },
                        new { id = 2, total = 299.99, status = "Pending" }
                    }
                });
            })
            .WithName("GetSecureOrders");
    }
}

public record CreateProductDto(string Name, decimal Price);
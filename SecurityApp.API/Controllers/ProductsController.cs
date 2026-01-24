using Microsoft.AspNetCore.Mvc;
using SecurityApp.API.Middleware;

namespace SecurityApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet("public")]
    public IActionResult GetPublicProducts()
    {
        return Ok(new
        {
            message = "Bu endpoint herkese açık, API Key gerekmez",
            products = new[]
            {
                new { id = 1, name = "Public Product 1", price = 10.99 },
                new { id = 2, name = "Public Product 2", price = 20.99 }
            }
        });
    }

    [HttpGet("protected")]
    [RequireApiKey]
    public IActionResult GetProtectedProducts()
    {
        return Ok(new
        {
            message = "Bu endpoint API Key ile korunuyor",
            products = new[]
            {
                new { id = 1, name = "Premium Product 1", price = 99.99 },
                new { id = 2, name = "Premium Product 2", price = 199.99 },
                new { id = 3, name = "Premium Product 3", price = 299.99 }
            }
        });
    }

    [HttpPost("protected")]
    [RequireApiKey]
    public IActionResult CreateProduct([FromBody] CreateProductRequest request)
    {
        return Ok(new
        {
            message = "Ürün başarıyla oluşturuldu",
            product = new { id = 100, name = request.Name, price = request.Price }
        });
    }

    [HttpGet("admin")]
    [RequireApiKey]
    public IActionResult GetAdminProducts()
    {
        return Ok(new
        {
            message = "Admin seviyesinde korumalı endpoint",
            statistics = new
            {
                totalProducts = 150,
                totalRevenue = 45000.50,
                activeUsers = 320
            }
        });
    }
}

public record CreateProductRequest(string Name, decimal Price);
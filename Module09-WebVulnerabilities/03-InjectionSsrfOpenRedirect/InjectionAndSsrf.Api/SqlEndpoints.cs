using Microsoft.EntityFrameworkCore;

namespace InjectionAndSsrf.Api;

public static class SqlEndpoints
{
    public static void MapSqlEndpoints(this WebApplication app)
    {
        // 1- The bug: the input becomes a part of the SQL text. FromSqlRaw does not protect a finished string.
        app.MapGet("/vulnerable/products", (string name, ShopDbContext db) =>
        {
            var sql = "SELECT * FROM Products WHERE IsSecret = 0 AND Name = '" + name + "'";
            return db.Products.FromSqlRaw(sql).Select(p => p.Name).ToListAsync();
        });

        // 2- The fix: LINQ, or FromSql with an interpolated string. Both send the input as a parameter.
        app.MapGet("/secure/products", (string name, ShopDbContext db) =>
            db.Products.Where(p => !p.IsSecret && p.Name == name).Select(p => p.Name).ToListAsync());

        app.MapGet("/secure/products-sql", (string name, ShopDbContext db) =>
            db.Products.FromSql($"SELECT * FROM Products WHERE IsSecret = 0 AND Name = {name}").Select(p => p.Name).ToListAsync());
    }
}

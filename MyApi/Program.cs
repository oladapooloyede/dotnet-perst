using Microsoft.EntityFrameworkCore;
using MyApi;

var builder = WebApplication.CreateBuilder(args);

// 1. Add PostgreSQL support
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// 2. Simple Endpoint to test the DB
app.MapGet("/products", async (AppDbContext db) => 
    await db.Products.ToListAsync());

app.MapPost("/products", async (Product product, AppDbContext db) => {
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
});

app.Run();

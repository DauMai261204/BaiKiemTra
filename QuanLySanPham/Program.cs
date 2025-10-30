using Microsoft.EntityFrameworkCore;
using QuanLySanPham.Data;
using QuanLySanPham.Repositories;
using QuanLySanPham.Repositories.Interfaces;
using QuanLySanPham.Services;
using QuanLySanPham.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);


// MVC
builder.Services.AddControllersWithViews();


// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// DI (SOLID: D – Dependency Inversion)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}


app.UseStaticFiles();
app.UseRouting();


// Route mặc định → vào Products/Index
app.MapControllerRoute(
name: "default",
pattern: "{controller=Products}/{action=Index}/{id?}");


app.Run();
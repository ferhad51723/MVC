using Microsoft.EntityFrameworkCore;
using WebAppMvc.DAL.Context;
using WebAppMvc.DAL.IRepository;
using WebAppMvc.DAL.Repository;
using WebAppMvc.Services.IServices;

var builder = WebApplication.CreateBuilder(args);

// 1. BURADA OLMALIDIR (Build-dən əvvəl)
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ProniaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Pronia")));

// Əgər Repository və Service istifadə edirsənsə, onları da bura əlavə et:
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build(); // Konteyner burada kilidlənir

// 2. MIDDLEWARE-LƏR (Build-dən sonra)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Route tənzimləmələri
app.MapControllerRoute(
    name: "default",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "admin",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


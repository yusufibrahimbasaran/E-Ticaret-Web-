using eticaretsitesi.Data;
using Microsoft.EntityFrameworkCore;
using FluentValidation.AspNetCore;
using FluentValidation;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews()
    .AddFluentValidation(fv => {
        fv.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    });

// Register AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Register Unit of Work
builder.Services.AddScoped<eticaretsitesi.Data.Repositories.Interfaces.IUnitOfWork, eticaretsitesi.Data.Repositories.UnitOfWork>();

builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.ICategoryService, eticaretsitesi.Services.Managers.CategoryManager>();
builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.IBrandService, eticaretsitesi.Services.Managers.BrandManager>();
builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.IProductService, eticaretsitesi.Services.Managers.ProductManager>();
builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.ICartService, eticaretsitesi.Services.Managers.CartManager>();
builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.IOrderService, eticaretsitesi.Services.Managers.OrderManager>();
builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.IUserService, eticaretsitesi.Services.Managers.UserManager>();
builder.Services.AddScoped<eticaretsitesi.Services.Interfaces.IFavoriteService, eticaretsitesi.Services.Managers.FavoriteManager>();

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Hata Yönetimi (Global Exception Middleware)
app.UseMiddleware<eticaretsitesi.Middlewares.ExceptionMiddleware>();

if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Initialize the database with sample data
eticaretsitesi.Data.DbSeeder.Seed(app.Services);

app.Run();

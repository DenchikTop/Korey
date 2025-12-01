using Microsoft.EntityFrameworkCore;
using TourismKorea.Models;
using TourismKorea.Services; // Эта строка важна!

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов в контейнер
builder.Services.AddControllersWithViews();

// Регистрация контекста базы данных
builder.Services.AddDbContext<TourismContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация сервисов
builder.Services.AddScoped<ITourismService, TourismService>();
builder.Services.AddScoped<ITourService, TourService>(); // TourService должен быть в пространстве имен TourismKorea.Services

var app = builder.Build();

// Конфигурация пайплайна HTTP-запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
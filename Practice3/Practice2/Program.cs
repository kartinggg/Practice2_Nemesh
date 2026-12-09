
using Microsoft.EntityFrameworkCore;
using RentalPoint.Data;
using RentalPoint.Services;
using RentalPoint.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Підключення бази даних
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Реєстрація сервісу
builder.Services.AddScoped<IEquipmentService, EquipmentService>();

// Підключення налаштувань
builder.Services.Configure<PagingOptions>(
    builder.Configuration.GetSection("Paging"));

builder.Services.Configure<RentalOptions>(
    builder.Configuration.GetSection("Rental"));

// Підключення Razor Pages
builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles();

app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();

    await next();

    sw.Stop();

    app.Logger.LogInformation(
        "{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        sw.ElapsedMilliseconds);
});

// Обробка HTTP-помилок
app.UseStatusCodePagesWithReExecute("/StatusCode", "?code={0}");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

app.Run();

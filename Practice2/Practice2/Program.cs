
var builder = WebApplication.CreateBuilder(args); // Створює будівник вебзастосунку.

// Додає необхідні сервіси до контейнера.
builder.Services.AddRazorPages(); // Підключає підтримку Razor Pages.

var app = builder.Build(); // Створює вебзастосунок.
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

// Налаштовує конвеєр обробки HTTP-запитів.
if (!app.Environment.IsDevelopment()) // Перевіряє, чи не запущено режим розробки.
{
    app.UseExceptionHandler("/Error"); // Перенаправляє на сторінку помилки.
    app.UseHsts(); // Вмикає захист за допомогою HSTS.
}

app.UseHttpsRedirection(); // Перенаправляє HTTP-запити на HTTPS.

app.UseRouting(); // Вмикає маршрутизацію запитів.

app.UseAuthorization(); // Вмикає перевірку дозволів користувачів.

app.MapStaticAssets(); // Підключає статичні файли.

app.MapRazorPages() // Реєструє сторінки Razor Pages.
   .WithStaticAssets(); // Підключає статичні ресурси сторінок.
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");
app.Run(); // Запускає вебзастосунок.

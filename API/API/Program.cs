
using API.Application;
using API.Infrastructure;
using API.Domain; // Потрібно для ендпоінта

// =================== ШАР ПРЕЗЕНТАЦІЇ (API) ===================

var builder = WebApplication.CreateBuilder(args);

// --- Налаштування сервісів (Dependency Injection) ---

// Реєструємо наші сервіси та репозиторії
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, BogusUserRepository>();

// Додаємо сервіси Swagger (вже мали бути тут)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Налаштування HTTP Pipeline ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- Визначення кінцевих точок (Endpoints) ---

app.MapGet("/api/user/random", (IUserService userService) =>
{
    // API викликає BLL (IUserService), він нічого не знає про Bogus.
    return Results.Ok(userService.GetNewRandomUser());
})
.WithName("GetRandomUser")
.WithSummary("Отримати випадкового користувача")
// Повертаємо User (з Domain), щоб Swagger знав, як виглядає відповідь
.Produces<User>();

// Запускаємо додаток
app.Run();
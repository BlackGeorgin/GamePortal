using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add Entity Framework Core with MSSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
    "Server=ERROR\\SQLEXPRESS;Database=GamePortal;Trusted_Connection=true;";
builder.Services.AddDbContext<GamePortalContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Apply migrations and seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<GamePortalContext>();
    // Миграции не применяются автоматически, т.к. переносится на другой ПК
    // context.Database.Migrate();
    SeedDatabase(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

void SeedDatabase(GamePortalContext context)
{
    try
    {
        // Check if data already exists
        if (context.GameStudios.Any())
            return;

        // Add Game Studios
        var studios = new List<GameStudio>
        {
            new GameStudio 
            { 
                Name = "Naughty Dog", 
                Description = "Доставляет впечатляющие экшены и приключения",
                WebsiteUrl = "https://www.naughtydog.com",
                LogoUrl = "https://via.placeholder.com/200",
                FoundedYear = new DateTime(1984, 1, 1)
            },
            new GameStudio 
            { 
                Name = "FromSoftware", 
                Description = "Создатель легендарных сложных игр",
                WebsiteUrl = "https://www.fromsoftware.jp",
                LogoUrl = "https://via.placeholder.com/200",
                FoundedYear = new DateTime(1986, 1, 1)
            },
            new GameStudio 
            { 
                Name = "CD Projekt Red", 
                Description = "Разработчик Cyberpunk и The Witcher",
                WebsiteUrl = "https://www.cdprojektred.com",
                LogoUrl = "https://via.placeholder.com/200",
                FoundedYear = new DateTime(2002, 1, 1)
            },
            new GameStudio 
            { 
                Name = "Rockstar Games", 
                Description = "Создатель Grand Theft Auto",
                WebsiteUrl = "https://www.rockstargames.com",
                LogoUrl = "https://via.placeholder.com/200",
                FoundedYear = new DateTime(1998, 1, 1)
            }
        };
        context.GameStudios.AddRange(studios);
        context.SaveChanges();

        // Add Games
        var games = new List<Game>
        {
            new Game 
            { 
                Title = "The Last of Us Part II", 
                Description = "Эпическое продолжение легендарного экшена",
                Price = 59.99m, 
                Genre = "Action-Adventure",
                ReleaseDate = new DateTime(2020, 6, 19),
                PosterUrl = "https://via.placeholder.com/300x400",
                StudioId = studios[0].Id
            },
            new Game 
            { 
                Title = "Elden Ring", 
                Description = "Сложная ролевая игра от создателей Dark Souls",
                Price = 59.99m, 
                Genre = "Action RPG",
                ReleaseDate = new DateTime(2022, 2, 25),
                PosterUrl = "https://via.placeholder.com/300x400",
                StudioId = studios[1].Id
            },
            new Game 
            { 
                Title = "Cyberpunk 2077", 
                Description = "Ролевая игра в мире будущего",
                Price = 49.99m, 
                Genre = "RPG",
                ReleaseDate = new DateTime(2020, 12, 10),
                PosterUrl = "https://via.placeholder.com/300x400",
                StudioId = studios[2].Id
            },
            new Game 
            { 
                Title = "Grand Theft Auto VI", 
                Description = "Следующее поколение серии GTA",
                Price = 69.99m, 
                Genre = "Action",
                ReleaseDate = new DateTime(2025, 9, 14),
                PosterUrl = "https://via.placeholder.com/300x400",
                StudioId = studios[3].Id
            }
        };
        context.Games.AddRange(games);
        context.SaveChanges();

        // Add News
        var news = new List<News>
        {
            new News 
            { 
                Title = "Announced: The Last of Us Part III", 
                Content = "Naughty Dog объявила о разработке третьей части The Last of Us с новой историей и героями.",
                PublishedDate = DateTime.UtcNow.AddDays(-5),
                GameId = games[0].Id,
                ImageUrl = "https://via.placeholder.com/800x400"
            },
            new News 
            { 
                Title = "Elden Ring: Shadow of the Erdtree DLC", 
                Content = "Выпущено крупное расширение с новыми боссами и областями для исследования.",
                PublishedDate = DateTime.UtcNow.AddDays(-10),
                GameId = games[1].Id,
                ImageUrl = "https://via.placeholder.com/800x400"
            },
            new News 
            { 
                Title = "Cyberpunk 2077 4.0 Update Released", 
                Content = "Масштабное обновление улучшает геймплей, графику и стабильность игры.",
                PublishedDate = DateTime.UtcNow.AddDays(-3),
                GameId = games[2].Id,
                ImageUrl = "https://via.placeholder.com/800x400"
            }
        };
        context.News.AddRange(news);
        context.SaveChanges();

        // Add Merchandise
        var merchandise = new List<Merchandise>
        {
            new Merchandise 
            { 
                Name = "Elden Ring Figma Malenia", 
                Description = "Подвижная фигурка персонажа Malenia из Elden Ring",
                Price = 79.99m, 
                StudioId = studios[1].Id,
                ImageUrl = "https://via.placeholder.com/300x300",
                Category = "Фигурки",
                StockQuantity = 50
            },
            new Merchandise 
            { 
                Name = "Cyberpunk 2077 Hoodie", 
                Description = "Удобная толстовка с логотипом Cyberpunk 2077",
                Price = 49.99m, 
                StudioId = studios[2].Id,
                ImageUrl = "https://via.placeholder.com/300x300",
                Category = "Одежда",
                StockQuantity = 100
            },
            new Merchandise 
            { 
                Name = "GTA VI Baseball Cap", 
                Description = "Классическая бейсболка с логотипом Grand Theft Auto VI",
                Price = 24.99m, 
                StudioId = studios[3].Id,
                ImageUrl = "https://via.placeholder.com/300x300",
                Category = "Аксессуары",
                StockQuantity = 200
            },
            new Merchandise 
            { 
                Name = "The Last of Us Artbook", 
                Description = "Официальная книга с концептуальным искусством The Last of Us",
                Price = 44.99m, 
                StudioId = studios[0].Id,
                ImageUrl = "https://via.placeholder.com/300x300",
                Category = "Книги",
                StockQuantity = 30
            }
        };
        context.Merchandise.AddRange(merchandise);
        context.SaveChanges();

        // Add Users
        var users = new List<User>
        {
            new User { Name = "Иван Петров", Email = "ivan@example.com", Phone = "+7 999 123 45 67" },
            new User { Name = "Мария Сидорова", Email = "maria@example.com", Phone = "+7 999 234 56 78" },
            new User { Name = "Алексей Иванов", Email = "alex@example.com", Phone = "+7 999 345 67 89" }
        };
        context.Users.AddRange(users);
        context.SaveChanges();

        // Add Orders with items
        var orders = new List<Order>
        {
            new Order { UserId = users[0].Id, TotalPrice = 124.98m, Status = "Completed" },
            new Order { UserId = users[1].Id, TotalPrice = 49.99m, Status = "Pending" },
            new Order { UserId = users[2].Id, TotalPrice = 74.98m, Status = "Completed" }
        };
        context.Orders.AddRange(orders);
        context.SaveChanges();

        // Add Order Items
        var orderItems = new List<OrderItem>
        {
            new OrderItem { OrderId = orders[0].Id, MerchandiseId = merchandise[0].Id, Quantity = 1, Price = 79.99m },
            new OrderItem { OrderId = orders[0].Id, MerchandiseId = merchandise[1].Id, Quantity = 1, Price = 44.99m },
            new OrderItem { OrderId = orders[1].Id, MerchandiseId = merchandise[2].Id, Quantity = 2, Price = 24.99m },
            new OrderItem { OrderId = orders[2].Id, MerchandiseId = merchandise[3].Id, Quantity = 1, Price = 44.99m },
            new OrderItem { OrderId = orders[2].Id, MerchandiseId = merchandise[2].Id, Quantity = 1, Price = 29.99m }
        };
        context.OrderItems.AddRange(orderItems);
        context.SaveChanges();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при заполнении БД: {ex.Message}");
    }
}

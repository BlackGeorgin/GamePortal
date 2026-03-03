# 🎮 Game Industry Portal - .NET 9 Web Application

Профессиональное веб-приложение для новостного портала игровой индустрии с возможностью продажи игр и мерча от игровых студий.

## ✨ Особенности

- ✅ Построено на **ASP.NET Core 9** с использованием Razor Pages
- ✅ Интегрировано **Entity Framework Core 9** для работы с БД
- ✅ Поддержка **SQL Server** (можно использовать LocalDB)
- ✅ Полная система миграций БД
- ✅ Соответствие **3 нормальной форме (3NF)** для базы данных
- ✅ Минимум **7 сущностей** (User, GameStudio, Game, News, Merchandise, Order, OrderItem)
- ✅ Современный, удобный интерфейс на Bootstrap 5
- ✅ Полная система навигации и структурированный контент
- ✅ Автоматическое заполнение БД примерными данными

## 📋 Структура проекта

```
GamePortal/
├── Models/                 # Сущности БД
│   ├── User.cs            # Пользователи
│   ├── GameStudio.cs      # Студии разработчики
│   ├── Game.cs            # Игры
│   ├── News.cs            # Новости
│   ├── Merchandise.cs     # Товары мерча
│   ├── Order.cs           # Заказы
│   └── OrderItem.cs       # Элементы заказов
├── Data/
│   ├── GamePortalContext.cs  # DbContext
│   └── Migrations/           # Миграции БД
├── Pages/                  # Razor Pages
│   ├── Index.cshtml       # Главная страница
│   ├── Games.cshtml       # Каталог игр
│   ├── GameDetails.cshtml # Детали игры
│   ├── News.cshtml        # Все новости
│   ├── NewsDetail.cshtml  # Детальная новость
│   ├── Shop.cshtml        # Магазин мерча
│   └── Shared/_Layout.cshtml  # Макет приложения
├── wwwroot/               # Статические файлы (CSS, JS)
├── appsettings.json       # Конфигурация приложения
└── Program.cs             # Точка входа приложения
```

## 📊 Схема БД (3NF)

### Сущности:

1. **User** (Пользователи)
   - Id (PK)
   - Name
   - Email (UNIQUE)
   - Phone
   - CreatedAt

2. **GameStudio** (Студии)
   - Id (PK)
   - Name
   - Description
   - WebsiteUrl
   - LogoUrl
   - FoundedYear

3. **Game** (Игры)
   - Id (PK)
   - Title
   - Description
   - Price
   - Genre
   - ReleaseDate
   - PosterUrl
   - StudioId (FK → GameStudio)

4. **News** (Новости)
   - Id (PK)
   - Title
   - Content
   - PublishedDate
   - ImageUrl
   - GameId (FK → Game)

5. **Merchandise** (Мерч)
   - Id (PK)
   - Name
   - Description
   - Price
   - Category
   - ImageUrl
   - StockQuantity
   - StudioId (FK → GameStudio)

6. **Order** (Заказы)
   - Id (PK)
   - UserId (FK → User)
   - OrderDate
   - TotalPrice
   - Status

7. **OrderItem** (Элементы заказа)
   - Id (PK)
   - OrderId (FK → Order)
   - MerchandiseId (FK → Merchandise)
   - Quantity
   - Price

## 🚀 Быстрый старт

### Требования

- .NET 9 SDK или выше
- SQL Server (LocalDB) или SQL Server Express
- Visual Studio Code, Visual Studio, или другой IDE

### Установка и запуск

1. **Перейти в папку проекта:**
   ```bash
   cd GamePortal
   ```

2. **Восстановить зависимости:**
   ```bash
   dotnet restore
   ```

3. **Применить миграции (будут применены автоматически при запуске):**
   ```bash
   dotnet ef database update
   ```

4. **Запустить приложение:**
   ```bash
   dotnet run
   ```

   Или выполнить сборку и запуск:
   ```bash
   dotnet build
   dotnet run --no-build
   ```

5. **Открыть в браузере:**
   ```
   https://localhost:5001
   ```

## 📝 Основные страницы

- **Главная страница** (`/`) - Последние новости, популярные игры
- **Каталог игр** (`/Games`) - Все доступные игры с фильтрацией
- **Детали игры** (`/Games/{id}`) - Подробная информация об игре
- **Новости** (`/News`) - Все новости с информацией о игре
- **Деталь новости** (`/NewDetails/{id}`) - Полная новость с рекомендациями
- **Магазин мерча** (`/Shop`) - Каталог товаров с возможностью покупки

## 🔧 Конфигурация БД

### Строка подключения в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GamePortalDb;Trusted_Connection=true;"
  }
}
```

### Для использования SQL Server:

```json
"DefaultConnection": "Server=YOUR_SERVER;Database=GamePortalDb;User Id=sa;Password=YOUR_PASSWORD;"
```

## 💾 Миграции базы данных

### Просмотр существующих миграций:

```bash
dotnet ef migrations list
```

### Создание новой миграции (после изменения моделей):

```bash
dotnet ef migrations add МаваМиграции
```

### Откат последней миграции:

```bash
dotnet ef migrations remove
```

### Полный откат БД:

```bash
dotnet ef database update 0
```

## 📦 Установленные NuGet пакеты

- `Microsoft.EntityFrameworkCore` (v9.0.0)
- `Microsoft.EntityFrameworkCore.SqlServer` (v9.0.0)
- `Microsoft.EntityFrameworkCore.Tools` (v9.0.0)
- ASP.NET Core 9 встроенные пакеты

## 🎨 Стиль и дизайн

- **CSS Framework:** Bootstrap 5
- **Цветовая схема:** Синий-фиолетовый градиент (#667eea, #764ba2)
- **Типография:** Segoe UI, система шрифтов без засечек
- **Анимации:** Плавные переходы и эффекты наведения
- **Адаптивность:** Полная поддержка мобильных устройств

## 🗄️ Примеры данных

Приложение автоматически заполняется примерными данными:

- **4 студии**: Naughty Dog, FromSoftware, CD Projekt Red, Rockstar Games
- **4 игры**: The Last of Us Part II, Elden Ring, Cyberpunk 2077, GTA VI
- **3 новости** с содержимым
- **4 товара мерча** разных категорий
- **3 пользователя** с заказами

## 🔐 Безопасность

- ✅ SQL Injection protection (благодаря Entity Framework)
- ✅ CSRF protection (встроена в ASP.NET Core)
- ✅ XSS protection (Razor Pages автоматически кодируют вывод)
- ⚠️ Аутентификация: требует реализации (можно добавить ASP.NET Identity)

## 🚀 План развития

- [ ] Система аутентификации и авторизации (Identity)
- [ ] Корзина покупок с сеансом
- [ ] Система обработки платежей
- [ ] Комментарии и рейтинги
- [ ] Поларка продуктов и новостей
- [ ] API (REST) для мобильного приложения
- [ ] Кэширование с Redis
- [ ] Логирование и мониторинг

## 📞 Контакты и поддержка

- Email: info@gameportal.com
- Телефон: +7 (900) 123-45-67
- Часы работы: Пн-Пт 9:00 - 18:00

## 📄 Лицензия

MIT License - свободно используйте этот проект в своих целях.

---

**Создано на:** ASP.NET Core 9 + Entity Framework Core 9
**Дата создания:** 28 февраля 2026 г.

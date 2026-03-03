using Microsoft.EntityFrameworkCore;
using GamePortal.Models;

namespace GamePortal.Data;

public class GamePortalContext : DbContext
{
    public GamePortalContext(DbContextOptions<GamePortalContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<GameStudio> GameStudios { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<Merchandise> Merchandise { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);
        modelBuilder.Entity<User>()
            .Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(200);
        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        // GameStudio configuration
        modelBuilder.Entity<GameStudio>()
            .HasKey(gs => gs.Id);
        modelBuilder.Entity<GameStudio>()
            .Property(gs => gs.Name)
            .IsRequired()
            .HasMaxLength(200);
        modelBuilder.Entity<GameStudio>()
            .HasMany(gs => gs.Games)
            .WithOne(g => g.Studio)
            .HasForeignKey(g => g.StudioId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<GameStudio>()
            .HasMany(gs => gs.MerchandiseItems)
            .WithOne(m => m.Studio)
            .HasForeignKey(m => m.StudioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Game configuration
        modelBuilder.Entity<Game>()
            .HasKey(g => g.Id);
        modelBuilder.Entity<Game>()
            .Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(200);
        modelBuilder.Entity<Game>()
            .Property(g => g.Price)
            .HasPrecision(10, 2);
        modelBuilder.Entity<Game>()
            .HasMany(g => g.News)
            .WithOne(n => n.Game)
            .HasForeignKey(n => n.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // News configuration
        modelBuilder.Entity<News>()
            .HasKey(n => n.Id);
        modelBuilder.Entity<News>()
            .Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(300);
        modelBuilder.Entity<News>()
            .Property(n => n.Content)
            .IsRequired();

        // Merchandise configuration
        modelBuilder.Entity<Merchandise>()
            .HasKey(m => m.Id);
        modelBuilder.Entity<Merchandise>()
            .Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(200);
        modelBuilder.Entity<Merchandise>()
            .Property(m => m.Price)
            .HasPrecision(10, 2);
        modelBuilder.Entity<Merchandise>()
            .HasMany(m => m.OrderItems)
            .WithOne(oi => oi.Merchandise)
            .HasForeignKey(oi => oi.MerchandiseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Order configuration
        modelBuilder.Entity<Order>()
            .HasKey(o => o.Id);
        modelBuilder.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasPrecision(12, 2);
        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>()
            .HasKey(oi => oi.Id);
        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.Price)
            .HasPrecision(10, 2);

        // Cart configuration
        modelBuilder.Entity<Cart>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<Cart>()
            .HasOne(c => c.User)
            .WithMany(u => u.Carts)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Cart>()
            .HasMany(c => c.Items)
            .WithOne(ci => ci.Cart)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        // CartItem configuration
        modelBuilder.Entity<CartItem>()
            .HasKey(ci => ci.Id);
        modelBuilder.Entity<CartItem>()
            .Property(ci => ci.Price)
            .HasPrecision(10, 2);
        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Game)
            .WithMany()
            .HasForeignKey(ci => ci.GameId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Merchandise)
            .WithMany()
            .HasForeignKey(ci => ci.MerchandiseId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for better query performance
        modelBuilder.Entity<Game>()
            .HasIndex(g => g.StudioId);
        modelBuilder.Entity<News>()
            .HasIndex(n => n.GameId);
        modelBuilder.Entity<Merchandise>()
            .HasIndex(m => m.StudioId);
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.UserId);
        modelBuilder.Entity<OrderItem>()
            .HasIndex(oi => new { oi.OrderId, oi.MerchandiseId });
    }
}

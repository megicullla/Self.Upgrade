using Microsoft.EntityFrameworkCore;

namespace Self.Upgrade._4point.Common;

internal class ApplicationContext : DbContext
{
    public DbSet<Company> Companies { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(@"Host=localhost;Port=5434;Database=LoadingDB;Username=postgres;Password=postgres")
            //.UseLazyLoadingProxies()
            // УДАЛИТЬ ПРИ ТЕСТЕ ЛЕНИВОЙ ЗАГРУЗКИ
            ;
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Конфигурация сущности User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users"); // Название таблицы
            entity.HasKey(u => u.Id); // Первичный ключ
            entity.Property(u => u.Name)
                  .IsRequired() // Обязательное поле
                  .HasMaxLength(100); // Максимальная длина
            entity.HasIndex(u => u.CompanyId)
                  .IsUnique(); // Уникальный индекс на Email
        });
    }
}

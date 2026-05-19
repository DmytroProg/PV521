using DictionaryApp.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DictionaryApp.Storage;

public class DataContext : DbContext
{
    /*public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }*/

    // як ми зєднюємось з БД
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=DictionaryAppDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
    }

    // описали настройки таблиць і колонок
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }

    public DbSet<DictionaryItem> Dictionaries { get; set; }
    public DbSet<User> Users { get; set; }
}
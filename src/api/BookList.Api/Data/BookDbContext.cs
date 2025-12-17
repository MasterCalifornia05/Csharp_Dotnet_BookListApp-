using BookList.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookList.Api.Data;

public class BookDbContext : DbContext
{
    public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(256);
        modelBuilder.Entity<Book>().Property(b => b.Author).IsRequired().HasMaxLength(256);
    }
}
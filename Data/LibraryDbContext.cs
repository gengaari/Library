using LibraryMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMvc.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<BookHistory> BookHistories => Set<BookHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasKey(b => b.Id);
            modelBuilder.Entity<BookHistory>().HasKey(h => h.Id);
        }

    }
}

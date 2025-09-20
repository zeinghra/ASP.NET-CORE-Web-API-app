using firstRestfulApi.Models;
using Microsoft.EntityFrameworkCore;

namespace firstRestfulApi.Data
{
    public class FirstApiContext : DbContext
    {
        public FirstApiContext(DbContextOptions<FirstApiContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Year = 1925 },
                new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", Year = 1960 },
                new Book { Id = 3, Title = "1984", Author = "George Orwell", Year = 1949 },
                new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", Year = 1813 },
                new Book { Id = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Year = 1951 }
                );
        }

        public DbSet<Book> Books { get; set; }

    }
}

using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data.Data.Seed
{
    public static class SeedExtensions
    {
        public static ModelBuilder SeedAuthors(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "George Orwell" },
                new Author { Id = 2, Name = "J.K. Rowling" },
                new Author { Id = 3, Name = "Gabriel García Márquez" },
                new Author { Id = 4, Name = "Toni Morrison" },
                new Author { Id = 5, Name = "Fyodor Dostoevsky" }
            );

            return modelBuilder;
        }

        public static ModelBuilder SeedCategories(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction" },
                new Category { Id = 2, Name = "Science Fiction" },
                new Category { Id = 3, Name = "Mystery" },
                new Category { Id = 4, Name = "Biography" },
                new Category { Id = 5, Name = "Classic Literature" }
            );

            return modelBuilder;
        }

        public static ModelBuilder SeedBooks(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", ISBN = 451524935, PublishYear = new DateTime(1949, 6, 8), AuthorId = 1, CategoryId = 5 },
                new Book { Id = 2, Title = "Animal Farm", ISBN = 451526342, PublishYear = new DateTime(1945, 8, 17), AuthorId = 1, CategoryId = 5 },
                new Book { Id = 3, Title = "Harry Potter and the Philosopher's Stone", ISBN = 439708180, PublishYear = new DateTime(1997, 6, 26), AuthorId = 2, CategoryId = 1 },
                new Book { Id = 4, Title = "Harry Potter and the Chamber of Secrets", ISBN = 439064873, PublishYear = new DateTime(1998, 7, 2), AuthorId = 2, CategoryId = 1 },
                new Book { Id = 5, Title = "One Hundred Years of Solitude", ISBN = 060883287, PublishYear = new DateTime(1967, 5, 30), AuthorId = 3, CategoryId = 5 },
                new Book { Id = 6, Title = "Beloved", ISBN = 140033416, PublishYear = new DateTime(1987, 9, 2), AuthorId = 4, CategoryId = 5 },
                new Book { Id = 7, Title = "The Brothers Karamazov", ISBN = 374528379, PublishYear = new DateTime(1880, 1, 1), AuthorId = 5, CategoryId = 5 }
            );

            return modelBuilder;
        }

        public static ModelBuilder SeedLoans(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Loan>().HasData(
                new Loan { Id = 1, BorrowerName = "Alice Johnson", LoanDate = new DateTime(2024, 1, 10), ReturnDate = new DateTime(2024, 1, 24), BookId = 1 },
                new Loan { Id = 2, BorrowerName = "Bob Smith", LoanDate = new DateTime(2024, 2, 5), ReturnDate = new DateTime(2024, 2, 19), BookId = 3 },
                new Loan { Id = 3, BorrowerName = "Carol White", LoanDate = new DateTime(2024, 3, 1), ReturnDate = new DateTime(2024, 3, 15), BookId = 7 },
                new Loan { Id = 4, BorrowerName = "David Brown", LoanDate = new DateTime(2024, 3, 10), ReturnDate = new DateTime(2024, 3, 24), BookId = 5 },
                new Loan { Id = 5, BorrowerName = "Eva Martinez", LoanDate = new DateTime(2024, 4, 1), ReturnDate = new DateTime(2024, 4, 15), BookId = 2 }
            );

            return modelBuilder;
        }
    }
}
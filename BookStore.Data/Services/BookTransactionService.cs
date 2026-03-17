using BookStore.Data.Data;
using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BookStore.Data.Services
{
    public class CreateBookRequest
    {
        public string AuthorName { get; set; }
        public string CategoryName { get; set; }
        public string BookTitle { get; set; }
        public int BookISBN { get; set; }
        public DateTime PublishYear { get; set; }
    }

    public class BookTransactionService
    {
        private readonly LibraryDbContext _context;

        public BookTransactionService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<Book> AddAuthorCategoryBookAsync(CreateBookRequest request)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var author = await _context.Authors
                    .FirstOrDefaultAsync(a => a.Name == request.AuthorName);

                if (author == null)
                {
                    author = new Author { Name = request.AuthorName };
                    _context.Authors.Add(author);
                    await _context.SaveChangesAsync();  
                }

                var category = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name == request.CategoryName);

                if (category == null)
                {
                    category = new Category { Name = request.CategoryName };
                    _context.Categories.Add(category);
                    await _context.SaveChangesAsync();  
                }

                var book = new Book
                {
                    Title = request.BookTitle,
                    ISBN = request.BookISBN,
                    PublishYear = request.PublishYear,
                    AuthorId = author.Id,
                    CategoryId = category.Id
                };

                _context.Books.Add(book);
                await _context.SaveChangesAsync(); 

                await transaction.CommitAsync();

                return book;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
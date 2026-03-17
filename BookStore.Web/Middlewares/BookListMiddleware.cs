using BookStore.Data.Data;
using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Middlewares
{
    public class BookListMiddleware
    {
        public RequestDelegate Next { get; set; }

        public BookListMiddleware(RequestDelegate request)
        {
            Next = request;   
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if(context.Request.Path == "/books")
            {
                LibraryDbContext dbContext = new();
                List<Book> books = dbContext.Books.Include(b => b.Author).ToList();
                foreach(Book book in books)
                {
                    await context.Response.WriteAsync($"<p> {book.Title} : {book.Author.Name}$ </p>");
                    //Console.WriteLine(book);
                }
                 return;

            }
            await Next(context);
        }
    }
}

using BookStore.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Middlewares
{
    public class BookDetailsMiddleware
    {
        public RequestDelegate Next { get; set; }

        public BookDetailsMiddleware(RequestDelegate request)
        {
            Next = request;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path == "/bookInfo")
            {
                LibraryDbContext dBContext = new();
                int isbn = int.Parse(context.Request.Query["isbn"]);
                var book = dBContext.Books
                    .Include(b => b.Author)
                    .FirstOrDefault(b => b.ISBN == isbn);


                await context.Response.WriteAsync($"<p> {book.Title} : {book.Author.Name} </p>");
                return;
            }

            await Next(context);
        }
    }
}

using BookStore.Data.Data;
using BookStore.Data.Models;
using BookStore.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    internal class Program
    {
        private static object bookTransactionService;

        static async Task Main(string[] args)
        {
            LibraryDbContext dbContext = new();
            var authors = dbContext.Authors
                                   .Include(a => a.Books)
                                   .ThenInclude(b => b.Category);
            //foreach(var author in authors)
            //{
            //    Console.WriteLine($"{author.Id} - Author Name: {author.Name}");
            //    foreach(var book in author.Books)
            //    {
            //        Console.WriteLine($"{book.Id} - Book Name: {book.Title} - Category: {book.Category.Name}");
            //    }
            //    Console.WriteLine("------------------------------------------------------");
            //}

            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");


            Book mybook = dbContext.Books.Single(b => b.Id == 1);

            //Console.WriteLine($"Book Name: {mybook.Title} - Author Name: {mybook.Author.Name} - Category Name: {mybook.Category.Name}");

            Book theBook = dbContext.Books.Single(b => b.Id == 2);

            dbContext.Entry(theBook).Collection(b => b.Loans).Load();

            //foreach(Loan loan in theBook.Loans)
            //{
            //    Console.WriteLine(loan.BorrowerName);
            //}


            var request = new CreateBookRequest
            {
                AuthorName = "George Orwell",
                CategoryName = "Classic Literature",
                BookTitle = "Homage to Catalonia",
                BookISBN = 156584398,
                PublishYear = new DateTime(1938, 4, 25)
            };

            BookTransactionService bookTransactionService = new(dbContext);

            var theNewBook = await bookTransactionService.AddAuthorCategoryBookAsync(request);


            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");


            var myMember = new Member
            {
                Name = "Kariiim",
                MembershipDate = DateTime.UtcNow,
                LibraryCard = new LibraryCard
                {
                    CardNumber = 123456,
                    IssueDate = DateTime.UtcNow,
                    ExpiryDate = DateTime.UtcNow.AddYears(1)
                }
            };

            dbContext.Members.Add(myMember);
            dbContext.SaveChanges();

            //var member = dbContext.Members.FirstOrDefault(m => m.Id == 1);

            //Console.WriteLine("=== BEFORE CHANGE ===");
            //var beforeEntry = dbContext.ChangeTracker.Entries<Member>().FirstOrDefault();
            //Console.WriteLine($"Entity : {beforeEntry.Entity.GetType().Name}");
            //Console.WriteLine($"State  : {beforeEntry.State}");

            //member.Name = "Yasser Mohamed";

            //Console.WriteLine("\n=== AFTER CHANGE ===");
            //var afterEntry = dbContext.ChangeTracker.Entries<Member>().FirstOrDefault();
            //Console.WriteLine($"Entity : {afterEntry.Entity.GetType().Name}");
            //Console.WriteLine($"State  : {afterEntry.State}");

            //foreach (var prop in afterEntry.Properties.Where(p => p.IsModified))
            //{
            //    Console.WriteLine($"  Modified Property : {prop.Metadata.Name}");
            //    Console.WriteLine($"  Original Value    : {prop.OriginalValue}");
            //    Console.WriteLine($"  Current Value     : {prop.CurrentValue}");
            //}

            dbContext.SaveChanges();
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");


            Book myBook = await _getBookByISBNCompiled(dbContext, 60883287);

            //Console.WriteLine(myBook);

            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------------------------------------------------------");


            LibraryDbContext dbContext2 = new LibraryDbContext();
            var book1 = dbContext.Books.FirstOrDefault(b => b.Id == 1);
            var book2 = dbContext2.Books.FirstOrDefault(b => b.Id == 1);

            Console.WriteLine($"User1 loaded: {book1.Title} | RowVersion: {Convert.ToBase64String(book1.RowVersion)}");
            Console.WriteLine($"User2 loaded: {book2.Title} | RowVersion: {Convert.ToBase64String(book2.RowVersion)}");

            book1.Title = "Updated by User116677jj66611";
            dbContext.SaveChanges();
            Console.WriteLine("\n User1 saved successfully.");
            Console.WriteLine($"New RowVersion: {Convert.ToBase64String(book1.RowVersion)}");

            try
            {
                book2.Title = "Updated by User2";
                dbContext2.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine("\nConcurrency conflict detected!");

                foreach (var entry in ex.Entries)
                {
                    var proposedValues = entry.CurrentValues;

                    var databaseValues = entry.GetDatabaseValues();

                    Console.WriteLine($"\n  Proposed Title  : {proposedValues["Title"]}");
                    Console.WriteLine($"  Database Title  : {databaseValues["Title"]}");
                    Console.WriteLine($"  DB RowVersion   : {Convert.ToBase64String((byte[])databaseValues["RowVersion"])}");

                    entry.OriginalValues.SetValues(databaseValues);
                    Console.WriteLine("\nResolved: Kept database values (User1 wins).");

                }
            }

            //string name = "Yasser Mohamed";
            //var members = dbContext.Members
            //    .FromSql($"SELECT * FROM Members WHERE Name = {name}")
            //    .ToList();


            //string name1 = "ali";
            //var members1 = dbContext.Members
            //    .FromSqlRaw("SELECT * FROM Members WHERE Name = {0}", name)
            //    .ToList();

            //var members2 = dbContext.Members
            //    .FromSqlRaw($"SELECT * FROM Members WHERE Name = '{name}'")
            //    .ToList();

            //Console.WriteLine("------------------------------------------------------");
            //Console.WriteLine("------------------------------------------------------");
            //Console.WriteLine("------------------------------------------------------");


            //string name3 = "Yasser";
            //int rowsAffected = dbContext.Database
            //    .ExecuteSql($"UPDATE Members SET Name = 'Jane' WHERE Name = {name}");

            //Console.WriteLine($"Rows affected: {rowsAffected}");

            //dbContext.Database.ExecuteSql($"DELETE FROM Members WHERE Id = {1}");


            //var results = dbContext.Database
            //    .SqlQuery<string>($"SELECT Name FROM Members")
            //    .ToList();

            //var count = dbContext.Database
            //    .SqlQuery<int>($"SELECT COUNT(*) FROM Members")
            //    .Single();

            //Console.WriteLine($"Total Members: {count}");


        }

        private static readonly Func<LibraryDbContext, int, Task<Book>> _getBookByISBNCompiled =
    EF.CompileAsyncQuery((LibraryDbContext context, int ISBN) =>
        context.Books.FirstOrDefault(c => c.ISBN == ISBN));

        public static async Task<Book> GetBookByISBNAsync(int ISBN)
        {
            using var dbContext = new LibraryDbContext();
            var book = await _getBookByISBNCompiled(dbContext, ISBN);
            return book;
        }
    }
}

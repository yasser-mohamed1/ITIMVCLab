using BookStore.Data.Data;
using BookStore.Data.Models;
using BookStore.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Managers
{
    public class BookManager
    {
        private readonly LibraryDbContext _dbContext = new();

        public BookIndexViewModel GetIndexViewModel()
        {
            var books = _dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Select(b => new BookViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    CategoryName = b.Category != null ? b.Category.Name : string.Empty
                })
                .ToList();

            var categories = _dbContext.Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            return new BookIndexViewModel
            {
                Books = books,
                Categories = categories,
                SearchDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
            };
        }

        public BookDetailsViewModel? GetDetails(int id)
        {
            var book = _dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Attachments)
                .FirstOrDefault(b => b.Id == id);

            if (book == null) return null;

            return new BookDetailsViewModel
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                CategoryName = book.Category?.Name ?? string.Empty,
                Price = book.Price,
                ImagePaths = book.Attachments.Select(a => a.Path).ToList()
            };
        }

        public BookFormViewModel GetFormForAdd()
        {
            return new BookFormViewModel
            {
                Authors = GetAuthorSelectList(),
                Categories = GetCategorySelectList()
            };
        }

        public BookFormViewModel? GetFormForEdit(int id)
        {
            var book = _dbContext.Books
                .Include(b => b.Attachments)
                .FirstOrDefault(b => b.Id == id);
            if (book == null) return null;

            return new BookFormViewModel
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                PublishYear = book.PublishYear,
                Price = book.Price,
                AuthorId = book.AuthorId,
                CategoryId = book.CategoryId,
                Status = book.Status,
                IsRestricted = book.IsRestricted,
                RowVersion = book.RowVersion,
                ExistingImagePaths = book.Attachments.Select(a => a.Path).ToList(),
                Authors = GetAuthorSelectList(),
                Categories = GetCategorySelectList()
            };
        }

        public void Add(BookFormViewModel vm)
        {
            var book = new Book
            {
                Title = vm.Title,
                ISBN = vm.ISBN,
                PublishYear = vm.PublishYear,
                Price = vm.Price,
                AuthorId = vm.AuthorId,
                CategoryId = vm.CategoryId,
                Status = vm.Status,
                IsRestricted = vm.IsRestricted
            };

            _dbContext.Books.Add(book);
            _dbContext.SaveChanges();

            foreach (var path in vm.ImagePaths)
            {
                _dbContext.BookAttachments.Add(new BookAttachment
                {
                    Path = path,
                    BookId = book.Id
                });
            }
            _dbContext.SaveChanges();
        }

        public void Update(BookFormViewModel vm)
        {
            var book = new Book
            {
                Id = vm.Id,
                Title = vm.Title,
                ISBN = vm.ISBN,
                PublishYear = vm.PublishYear,
                Price = vm.Price,
                AuthorId = vm.AuthorId,
                CategoryId = vm.CategoryId,
                Status = vm.Status,
                IsRestricted = vm.IsRestricted,
                RowVersion = vm.RowVersion
            };

            _dbContext.Books.Update(book);
            _dbContext.SaveChanges();

            foreach (var path in vm.ImagePaths)
            {
                _dbContext.BookAttachments.Add(new BookAttachment
                {
                    Path = path,
                    BookId = vm.Id
                });
            }
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var book = _dbContext.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _dbContext.Books.Remove(book);
                _dbContext.SaveChanges();
            }
        }

        private List<SelectListItem> GetAuthorSelectList()
        {
            return _dbContext.Authors
                .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name ?? string.Empty })
                .ToList();
        }

        private List<SelectListItem> GetCategorySelectList()
        {
            return _dbContext.Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name ?? string.Empty })
                .ToList();
        }
    }
}

using BookStore.Data.Data;
using BookStore.Data.Models;
using BookStore.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Managers
{
    public class CategoryManager
    {
        private readonly LibraryDbContext _dbContext = new();

        public CategoryIndexViewModel GetIndexViewModel()
        {
            var categories = _dbContext.Categories
                .Include(c => c.Books)
                .Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    BooksCount = c.Books != null ? c.Books.Count : 0
                })
                .ToList();

            return new CategoryIndexViewModel
            {
                Categories = categories
            };
        }

        public CategoryDetailsViewModel? GetDetails(int id)
        {
            var category = _dbContext.Categories
                .Include(c => c.Books)
                .FirstOrDefault(c => c.Id == id);

            if (category == null) return null;

            return new CategoryDetailsViewModel
            {
                Id = category.Id,
                Name = category.Name,
                BooksCount = category.Books?.Count ?? 0,
                BookTitles = category.Books?.Select(b => b.Title).ToList() ?? new List<string>()
            };
        }

        public CategoryFormViewModel? GetFormForEdit(int id)
        {
            var category = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null) return null;

            return new CategoryFormViewModel
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public void Add(CategoryFormViewModel vm)
        {
            var category = new Category
            {
                Name = vm.Name
            };

            _dbContext.Categories.Add(category);
            _dbContext.SaveChanges();
        }

        public void Update(CategoryFormViewModel vm)
        {
            var category = new Category
            {
                Id = vm.Id,
                Name = vm.Name
            };

            _dbContext.Categories.Update(category);
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                _dbContext.Categories.Remove(category);
                _dbContext.SaveChanges();
            }
        }
    }
}

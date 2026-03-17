using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.Web.ViewModels
{
    public class BookFormViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ISBN { get; set; }
        public DateTime PublishYear { get; set; }
        public int Price { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public BookStatus Status { get; set; }
        public bool IsRestricted { get; set; }
        public byte[]? RowVersion { get; set; }

        // File uploads
        public List<IFormFile> Files { get; set; } = new();
        public List<string> ImagePaths { get; set; } = new();
        public List<string> ExistingImagePaths { get; set; } = new();

        // Dropdown data
        public List<SelectListItem> Authors { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
    }
}

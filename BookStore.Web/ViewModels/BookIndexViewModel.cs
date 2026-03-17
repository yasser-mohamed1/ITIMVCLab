using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.Web.ViewModels
{
    public class BookIndexViewModel
    {
        public List<BookViewModel> Books { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
        public string? SearchDate { get; set; }
    }
}

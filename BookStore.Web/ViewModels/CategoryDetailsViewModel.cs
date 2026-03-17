namespace BookStore.Web.ViewModels
{
    public class CategoryDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BooksCount { get; set; }
        public List<string> BookTitles { get; set; } = new();
    }
}

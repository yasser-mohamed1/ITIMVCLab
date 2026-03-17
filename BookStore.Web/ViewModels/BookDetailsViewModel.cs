namespace BookStore.Web.ViewModels
{
    public class BookDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ISBN { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int Price { get; set; }
        public string? SearchDate { get; set; }
        public List<string> ImagePaths { get; set; } = new();
    }
}

namespace BookStore.Data.Models
{
    public class LibraryCard : Base
    {
        public int CardNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}

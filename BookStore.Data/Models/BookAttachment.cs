namespace BookStore.Data.Models
{
    public class BookAttachment : Base
    {
        public string Path { get; set; }

        public int BookId { get; set; }
        public virtual Book Book { get; set; }
    }
}

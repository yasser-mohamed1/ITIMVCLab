namespace BookStore.Data.Models
{
    public class Author : Base
    {
        public string Name { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}

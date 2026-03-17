namespace BookStore.Data.Models
{
    public class Book : Base
    {
        public string Title { get; set; }
        public int ISBN { get; set; }
        public DateTime PublishYear { get; set; }
        public int AuthorId { get; set; }
        public virtual Author Author { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public BookStatus Status { get; set; }
        public int Price { get; set; }
        public bool IsRestricted { get; set; }
        public byte[] RowVersion { get; set; }
        public virtual ICollection<Loan> Loans { get; set; } = [];
        public virtual ICollection<BookAttachment> Attachments { get; set; } = [];
        public override string ToString()
        {
            return $"{Title} - {ISBN}";
        }
    }
}

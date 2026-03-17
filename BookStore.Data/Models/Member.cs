namespace BookStore.Data.Models
{
    public class Member : Base
    {
        public string Name { get; set; }
        public virtual LibraryCard LibraryCard { get; set; }
        public DateTime MembershipDate { get; set; }
        public int AgeInDays => DateTime.Now.Day - MembershipDate.Day;
        public virtual ICollection<Fine> Fines { get; set; }
    }
}

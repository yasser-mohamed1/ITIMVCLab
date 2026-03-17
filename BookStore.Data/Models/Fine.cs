namespace BookStore.Data.Models
{
    public class Fine : Base
    {
        public int Amount { get; set; }
        public string Reason { get; set; }
        public bool IsPaid { get; set; }
        public virtual Member Member { get; set; }
    }
}

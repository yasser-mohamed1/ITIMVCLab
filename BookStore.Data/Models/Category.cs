using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Data.Models
{
    public class Category : Base
    {
        public string Name { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}

using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Data.Configuration
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);

            builder.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);

            builder.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId);

            builder.HasQueryFilter(b => !b.IsDeleted);

            builder.Property(b => b.Status)
                .HasConversion<string>()
                .HasDefaultValue(BookStatus.Available);

            builder.ToTable(b => b.HasCheckConstraint("CK_Product_MinPrice", "[Price] >= 0"));

            builder.ToTable(t =>
                t.HasCheckConstraint("CK_Product_IsRestricted", "Price <= 100 OR IsRestricted = 1")
            );

            builder.Property(b => b.RowVersion).IsRowVersion();
        }
    }
}

using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Data.Configuration
{
    public class BookAttachmentConfiguration : IEntityTypeConfiguration<BookAttachment>
    {
        public void Configure(EntityTypeBuilder<BookAttachment> builder)
        {
            builder.HasOne(ba => ba.Book)
                .WithMany(b => b.Attachments)
                .HasForeignKey(ba => ba.BookId);
        }
    }
}

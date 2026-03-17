using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Data.Configuration
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Ignore(m => m.AgeInDays);

            builder.ComplexProperty(m => m.LibraryCard);

            builder.Property<DateTime>("LastUpdated");
        }
    }
}

using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title)
                   .HasColumnType("varchar")
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(b => b.CoverImg)
               .IsRequired(false)
               .HasMaxLength(500);

            builder.Property(b => b.Description)
               .IsRequired()
               .HasMaxLength(2000);

            builder.Property(b => b.ISBN)
               .IsRequired()
               .HasMaxLength(20);

            builder.HasIndex(b => b.ISBN)
               .IsUnique();

            builder.Property(b => b.Price)
               .HasPrecision(10, 2)
               .IsRequired();

            builder.Property(b => b.Publisher)
               .IsRequired()
               .HasMaxLength(150);

            builder.Property(b => b.PublishYear)
               .IsRequired()
               .HasMaxLength(4);

            builder.Property(b => b.TotalCopies)
               .IsRequired()
               .HasDefaultValue(0);

            builder.Property(b => b.AvailableCopies)
               .IsRequired()
               .HasDefaultValue(0);
        }
    }
}

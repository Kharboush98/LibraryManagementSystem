using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class BorrowRecordConfigurations : IEntityTypeConfiguration<BorrowRecord>
    {
        public void Configure(EntityTypeBuilder<BorrowRecord> builder)
        {
            builder.Property(br => br.BorrowDate).HasDefaultValueSql("CAST(GETDATE() AS DATE)");

            builder.Property(br => br.DueDate).IsRequired(true);

            builder.Property(br => br.ReturnDate).IsRequired(false);

            builder.Property(br => br.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20)
                   .IsRequired();

            builder.HasOne(br => br.Book)
                   .WithMany(b => b.BorrowRecords)
                   .HasForeignKey(br => br.BookId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(br => br.Member)
                   .WithMany(m => m.BorrowRecords)
                   .HasForeignKey(br => br.MemberId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasKey(br => new { br.BookId, br.MemberId });
        }
    }
}

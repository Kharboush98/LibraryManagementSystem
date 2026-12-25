using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class AuthorConfigurations : IEntityTypeConfiguration<Authors>
    {
        public void Configure(EntityTypeBuilder<Authors> builder)
        {
            builder.Property(A => A.Name).HasColumnType("varchar").IsRequired().HasMaxLength(100);
            builder.Property(A => A.Nationality).HasColumnType("varchar").IsRequired().HasMaxLength(100);
            
            builder.Property(A => A.Email).HasMaxLength(100).IsRequired(false);

            builder.HasMany(A => A.Books)
                   .WithMany(B => B.Authors)
                   .UsingEntity(j => j.ToTable("BookAuthors"));

            builder.ToTable(A =>
            {
                A.HasCheckConstraint("CK_Email", "Email Like '_%@_%._%'");
            });
        }
    }
}

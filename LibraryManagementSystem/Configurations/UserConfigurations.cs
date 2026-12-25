using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace LibraryManagementSystem.Configurations;

public class UserConfigurations<T> : IEntityTypeConfiguration<T> where T : User
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
        builder.Property(u => u.FullName).HasColumnType("varchar(255)").IsRequired();

        builder.Property(u => u.Phone).HasColumnType("varchar(20)").IsRequired();
        builder.HasIndex(u => u.Phone).IsUnique().HasDatabaseName("IX_User_Phone");

        builder.Property(u => u.Email).IsRequired();
        builder.ToTable(u => u.HasCheckConstraint("CK_User_Email", "Email Like '_%@_%._%'"));

        builder.Property(u => u.DateOfBirth).IsRequired();
    }
}

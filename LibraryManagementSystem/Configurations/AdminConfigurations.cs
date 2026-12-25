using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace LibraryManagementSystem.Configurations;

public class AdminConfigurations : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasMany(ad => ad.Plans)
                .WithOne(p => p.Admin)
                .HasForeignKey(p => p.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(ad => ad.Authors)
                .WithOne(a => a.Admin)
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(ad => ad.Books)
                .WithOne(b => b.Admin)
                .HasForeignKey(b => b.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(ad => ad.Categories)
                .WithOne(c => c.Admin)
                .HasForeignKey(c => c.AdminId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}

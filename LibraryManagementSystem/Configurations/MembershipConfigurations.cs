using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations;

public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasOne(ms => ms.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(ms => ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ms => ms.Member)
                .WithMany(m => m.Memberships)
                .HasForeignKey(ms => ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasKey(ms => new { ms.PlanId, ms.MemberId });

        builder.Property(ms => ms.StartDate).IsRequired();
        builder.Property(ms => ms.EndDate).IsRequired();
        builder.Property(m => m.MemberStatus).HasConversion<int>().IsRequired();
    }
}

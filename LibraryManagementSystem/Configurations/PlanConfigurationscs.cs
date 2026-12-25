using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations;

public class PlanConfigurationscs : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.Name).HasColumnType("varchar(100)").IsRequired();
        builder.Property(p => p.Description).HasColumnType("varchar(255)").IsRequired();
        builder.Property(p => p.Price).HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(p => p.DurationDays).IsRequired();
    }
}

using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Configurations;

public class MemberConfigurations : UserConfigurations<Member> , IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.Property(m => m.City).HasColumnType("varchar(50)").IsRequired();
        builder.Property(m => m.Street).HasColumnType("varchar(100)").IsRequired();
        builder.Property(m => m.BuildingNo).IsRequired();

        base.Configure(builder);
    }
}

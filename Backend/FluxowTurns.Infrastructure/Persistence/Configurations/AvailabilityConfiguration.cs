using FluxowTurns.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluxowTurns.Infrastructure.Persistence.Configurations;

public sealed class AvailabilityConfiguration : IEntityTypeConfiguration<Availability>
{
    public  void Configure(EntityTypeBuilder<Availability>builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartAt)
               .IsRequired();

        builder.Property(x => x.EndAt)
               .IsRequired();
               
        builder.Property(x => x.Status)
               .IsRequired();

    }
}
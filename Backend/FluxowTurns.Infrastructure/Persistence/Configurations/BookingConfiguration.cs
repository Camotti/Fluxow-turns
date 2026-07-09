using FluxowTurns.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluxowTurns.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ClientId)
               .IsRequired();
        builder.Property(x => x.AvailabilityId)
               .IsRequired();
        builder.Property(x => x.Status)
               .IsRequired();
        builder.Property(x => x.CreatedAt)
               .IsRequired();
                                    
    }
}
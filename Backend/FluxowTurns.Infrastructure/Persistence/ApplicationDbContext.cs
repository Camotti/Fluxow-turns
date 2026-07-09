using System.Dynamic;
using FluxowTurns.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace FluxowTurns.Infrastructure.Persistence;
public sealed class ApplicationDbContext: DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Availability> Availabilities => Set<Availability>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }


}
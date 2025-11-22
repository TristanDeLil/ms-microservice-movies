using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations.Domain;
using Microsoft.EntityFrameworkCore;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;

public abstract class DomainContextBase : DbContext
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<MovieEvent> MovieEvents { get; set; }
    public DbSet<Room> Rooms { get; set; }  
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MovieConfiguration());
        modelBuilder.ApplyConfiguration(new MovieEventConfiguration());
        modelBuilder.ApplyConfiguration(new RoomConfiguration());
        base.OnModelCreating(modelBuilder);

        modelBuilder.Seed();
    }
}
using Howestprime.Movies.Domain.Movies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever().HasColumnType("uuid"); // Fix: Use PostgreSQL type "uuid" for Guid, mag god me helpen
        builder.Property(m => m.Id).HasConversion(
            id => Guid.Parse(id.Value),
            value => new MovieId(value.ToString())
        );
        builder.Property(m => m.Title).IsRequired().HasMaxLength(250);
        builder.Property(m => m.Description).IsRequired().HasMaxLength(500);
        builder.Property(m => m.Year).IsRequired();
        builder.Property(m => m.Duration).IsRequired();
        builder.Property(m => m.Genre).IsRequired().HasMaxLength(250);
        builder.Property(m => m.Actors).IsRequired().HasMaxLength(250);
        builder.Property(m => m.AgeRating).IsRequired();
        builder.Property(m => m.PosterUrl).IsRequired().HasMaxLength(250);
    }
}

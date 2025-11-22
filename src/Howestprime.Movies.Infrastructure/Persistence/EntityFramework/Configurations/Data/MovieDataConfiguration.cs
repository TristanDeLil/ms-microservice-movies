using Howestprime.Movies.Application.Contracts.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public sealed class MovieDataConfiguration : IEntityTypeConfiguration<MovieData>
{
    public void Configure(EntityTypeBuilder<MovieData> builder)
    {
        builder.ToTable("Movies");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id);
        builder.Property(m => m.Title);
        builder.Property(m => m.Description);
        builder.Property(m => m.Year);
        builder.Property(m => m.Duration);
        builder.Property(m => m.Genre);
        builder.Property(m => m.Actors);
        builder.Property(m => m.AgeRating);
        builder.Property(m => m.PosterUrl);
        //builder.Property(m => m.Events);
    }
}

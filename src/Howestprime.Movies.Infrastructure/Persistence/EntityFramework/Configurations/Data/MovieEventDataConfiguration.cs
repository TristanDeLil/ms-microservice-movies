using Howestprime.Movies.Application.Contracts.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public sealed class MovieEventDataConfiguration : IEntityTypeConfiguration<MovieEventData>
{
    public void Configure(EntityTypeBuilder<MovieEventData> builder)
    {
        builder.ToTable("MovieEvents");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id);
        builder.Property(m => m.Time);
        builder.Property(m => m.MovieId);
        builder.Property(m => m.RoomId);
        builder.Property(m => m.Capacity);
        //builder.Property(m => m.Room);
        //builder.Property(m => m.Movie);

    }
}

using Howestprime.Movies.Domain.Facilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever().HasColumnType("uuid");
        builder.Property(r => r.Id).HasConversion(
            id => Guid.Parse(id.Value),
            value => new RoomId(value.ToString())
        );
        builder.Property(r => r.Name).IsRequired().HasMaxLength(250);
        builder.Property(r => r.Capacity).IsRequired();
    }
}

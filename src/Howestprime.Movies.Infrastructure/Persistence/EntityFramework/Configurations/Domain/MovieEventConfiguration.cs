using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Domain.Bookings;
using Howestprime.Movies.Domain.Bookings.Enums;
using Howestprime.Movies.Domain.MovieEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class MovieEventConfiguration : IEntityTypeConfiguration<MovieEvent>
{
    public void Configure(EntityTypeBuilder<MovieEvent> builder)
    {
        builder.ToTable("MovieEvents");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever().HasColumnType("uuid");
        builder.Property(m => m.Id).HasConversion(
            id => Guid.Parse(id.Value),
            value => new MovieEventId(value.ToString())
        );
        builder.Property(m => m.MovieId).IsRequired().HasColumnType("uuid");
        builder.Property(m => m.RoomId).IsRequired().HasColumnType("uuid");
        builder.Property(m => m.Time).IsRequired().HasColumnType("timestamp");
        builder.Property(m => m.Visitors).IsRequired();
        builder.Property(m => m.Capacity).IsRequired();
        // Configure this as List<Booking>  
        builder.Property(m => m.Bookings)
            .HasConversion(
                v => JsonSerializer.Serialize(v.Select(b => new BookingData
                {
                    Id = b.Id.Value,
                    MovieEventId = b.MovieEventId.Value,
                    BookingStatus = b.BookingStatus.ToString(),
                    PaymentStatus = b.PaymentStatus.ToString(),
                    StandardVisitors = b.StandardVisitors,
                    DiscountVisitors = b.DiscountVisitors,
                    SeatNumbers = b.SeatNumbers
                }), (JsonSerializerOptions)null),
                v => (JsonSerializer.Deserialize<List<BookingData>>(v, (JsonSerializerOptions)null) ?? new List<BookingData>())
                    .Select(d => Booking.Create(
                        new BookingId(d.Id),
                        new MovieEventId(d.MovieEventId),
                        Enum.Parse<BookingStatus>(d.BookingStatus),
                        Enum.Parse<PaymentStatus>(d.PaymentStatus),
                        d.StandardVisitors,
                        d.DiscountVisitors,
                        d.SeatNumbers
                    )).ToList()
            )
            .HasColumnType("jsonb")
            .IsRequired();
    }
}

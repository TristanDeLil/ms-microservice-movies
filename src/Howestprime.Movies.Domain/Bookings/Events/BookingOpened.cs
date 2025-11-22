using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Bookings.Events
{
    public sealed class BookingOpened : HowestprimeDomainEvent
    {
        public Guid BookingId { get; init; }
        public Guid MovieId { get; init; }
        public string Room { get; init; }
        public DateTime Time { get; init; }
        public int StandardVisitors { get; init; }
        public int DiscountVisitors { get; init; }
        public List<string> SeatNumbers { get; init; }

        public static BookingOpened Create(
            Guid bookingId,
            Guid movieId,
            string room,
            int standardVisitors,
            int discountVisitors,
            List<string> seatNumbers
            )
        {
            return new BookingOpened(bookingId, movieId, room, standardVisitors, discountVisitors, seatNumbers);
        }

        private BookingOpened(
            Guid bookingId,
            Guid movieId,
            string room,
            int standardVisitors,
            int discountVisitors,
            List<string> seatNumbers
            ) : base(nameof(BookingOpened))
        {
            BookingId = bookingId;
            MovieId = movieId;
            Room = room;
            StandardVisitors = standardVisitors;
            DiscountVisitors = discountVisitors;
            SeatNumbers = seatNumbers;
        }
    }
}

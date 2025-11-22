using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Bookings.Enums;
using Howestprime.Movies.Domain.MovieEvents;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Bookings
{
    public sealed class BookingId(string? id = "") : UuidEntityId(id);
    [Serializable]
    public class Booking : Entity<BookingId>
    {
        public new BookingId Id { get; private set; }
        public MovieEventId MovieEventId { get; private set; }
        public BookingStatus BookingStatus { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public int StandardVisitors { get; set; }
        public int DiscountVisitors { get; set; }
        public List<string> SeatNumbers { get; set; }

        public static Booking Create(
                BookingId id,
                MovieEventId movieEventId,
                BookingStatus bookingStatus,
                PaymentStatus paymentStatus,
                int standardVisitors,
                int discountVisitors,
                List<string> seatNumbers
            )
        {
            id ??= new BookingId();
            Booking booking = new Booking(
                id,
                movieEventId,
                bookingStatus,
                paymentStatus,
                standardVisitors,
                discountVisitors,
                seatNumbers
            );
            booking.ValidateState();
            //message broker
            

            return booking;
        }
        public Booking() : base(new BookingId())
        {
            SeatNumbers = new List<string>();
        }
        private Booking(
            BookingId id,
            MovieEventId movieEventId,
            BookingStatus bookingStatus,
            PaymentStatus paymentStatus,
            int standardVisitors,
            int discountVisitors,
            List<string> seatNumbers
        ) : base(id)
        {
            Id = id;
            MovieEventId = movieEventId;
            BookingStatus = bookingStatus;
            PaymentStatus = paymentStatus;
            StandardVisitors = standardVisitors;
            DiscountVisitors = discountVisitors;
            SeatNumbers = seatNumbers;
        }

        public static void EnsureValidBookingId(BookingId id)
        {
            if (id == null || string.IsNullOrEmpty(id.Value))
            {
                throw new ArgumentException("Invalid BookingId");
            }
        }
        public static void EnsureValidMovieEventId(MovieEventId id)
        {
            if (id == null || string.IsNullOrEmpty(id.Value))
            {
                throw new ArgumentException("Invalid MovieEventId");
            }
        }
        public static void EnsureValidBookingStatus(BookingStatus status)
        {
            if (!Enum.IsDefined(typeof(BookingStatus), status))
            {
                throw new ArgumentException("Invalid BookingStatus");
            }
        }
        public static void EnsureValidPaymentStatus(PaymentStatus status)
        {
            if (!Enum.IsDefined(typeof(PaymentStatus), status))
            {
                throw new ArgumentException("Invalid PaymentStatus");
            }
        }
        public static void EnsureValidStandardVisitors(int standardVisitors)
        {
            if (standardVisitors < 0)
            {
                throw new ArgumentException("Invalid StandardVisitors");
            }
        }
        public static void EnsureValidDiscountVisitors(int discountVisitors)
        {
            if (discountVisitors < 0)
            {
                throw new ArgumentException("Invalid DiscountVisitors");
            }
        }
        public static void EnsureValidSeatNumbers(List<string> seatNumbers)
        {
            if (seatNumbers == null || seatNumbers.Count == 0)
            {
                throw new ArgumentException("Invalid SeatNumbers");
            }
        }

        public override void ValidateState()
        {
            EnsureValidBookingId(Id);
            EnsureValidMovieEventId(MovieEventId);
            EnsureValidBookingStatus(BookingStatus);
            EnsureValidPaymentStatus(PaymentStatus);
            EnsureValidStandardVisitors(StandardVisitors);
            EnsureValidDiscountVisitors(DiscountVisitors);
            EnsureValidSeatNumbers(SeatNumbers);
        }
    }
}

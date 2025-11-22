using Howestprime.Movies.Domain.Bookings.Enums;
using Howestprime.Movies.Domain.Bookings;
using Howestprime.Movies.Domain.MovieEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Domain;

public class BookingTests
{
    [Fact]
    public void Create_ValidParameters_ShouldCreateBooking()
    {
        // Arrange
        var id = new BookingId("123e4567-e89b-12d3-a456-426614174000");
        var movieEventId = new MovieEventId("123e4567-e89b-12d3-a456-426614174002");
        var bookingStatus = BookingStatus.Open;
        var paymentStatus = PaymentStatus.Pending;
        var standardVisitors = 2;
        var discountVisitors = 1;
        var seatNumbers = new List<string> { "A1", "A2" };

        // Act
        var booking = Booking.Create(
            id,
            movieEventId,
            bookingStatus,
            paymentStatus,
            standardVisitors,
            discountVisitors,
            seatNumbers
        );

        // Assert
        Assert.NotNull(booking);
        Assert.Equal(id, booking.Id);
        Assert.Equal(movieEventId, booking.MovieEventId);
        Assert.Equal(bookingStatus, booking.BookingStatus);
        Assert.Equal(paymentStatus, booking.PaymentStatus);
        Assert.Equal(standardVisitors, booking.StandardVisitors);
        Assert.Equal(discountVisitors, booking.DiscountVisitors);
        Assert.Equal(seatNumbers, booking.SeatNumbers);
    }

    [Fact]
    public void EnsureValidBookingId_InvalidId_ShouldThrowException()
    {
        // Arrange
        BookingId? invalidId = null;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidBookingId(invalidId!));
    }

    [Fact]
    public void EnsureValidMovieEventId_InvalidId_ShouldThrowException()
    {
        // Arrange  
        MovieEventId? invalidId = null;

        // Act & Assert  
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidMovieEventId(invalidId!));
    }

    [Fact]
    public void EnsureValidBookingStatus_InvalidStatus_ShouldThrowException()
    {
        // Arrange
        BookingStatus invalidStatus = (BookingStatus)999;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidBookingStatus(invalidStatus));
    }

    [Fact]
    public void EnsureValidPaymentStatus_InvalidStatus_ShouldThrowException()
    {
        // Arrange
        PaymentStatus invalidStatus = (PaymentStatus)999;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidPaymentStatus(invalidStatus));
    }

    [Fact]
    public void EnsureValidDiscountVisitors_NegativeValue_ShouldThrowException()
    {
        // Arrange
        int invalidVisitors = -1;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidDiscountVisitors(invalidVisitors));
    }

    [Fact]
    public void EnsureValidSeatNumbers_NullOrEmpty_ShouldThrowException()
    {
        // Arrange
        List<string>? invalidSeatNumbers = null;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidSeatNumbers(invalidSeatNumbers!));

        // Arrange
        invalidSeatNumbers = new List<string>();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Booking.EnsureValidSeatNumbers(invalidSeatNumbers));
    }
}
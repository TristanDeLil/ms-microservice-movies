using Howestprime.Movies.Domain.Bookings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Domain.Events;

public class BookingOpenendTests
{
    [Fact]
    public void Create_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        Guid bookingId = Guid.NewGuid();
        Guid movieId = Guid.NewGuid();
        string room = "Room A";
        int standardVisitors = 5;
        int discountVisitors = 2;
        List<string> seatNumbers = new List<string> { "A1", "A2", "A3" };

        // Act
        var bookingOpened = BookingOpened.Create(bookingId, movieId, room, standardVisitors, discountVisitors, seatNumbers);

        // Assert
        Assert.Equal(bookingId, bookingOpened.BookingId);
        Assert.Equal(movieId, bookingOpened.MovieId);
        Assert.Equal(room, bookingOpened.Room);
        Assert.Equal(standardVisitors, bookingOpened.StandardVisitors);
        Assert.Equal(discountVisitors, bookingOpened.DiscountVisitors);
        Assert.Equal(seatNumbers, bookingOpened.SeatNumbers);
    }

}

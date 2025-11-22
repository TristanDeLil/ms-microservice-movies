using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Bookings;
using System;
using System.Collections.Generic;
using Xunit;

namespace UnitTests.Domain;

public class MovieEventTests
{
    [Fact]
    public void Create_ValidParameters_ReturnsMovieEvent()
    {
        // Arrange
        MovieEventId id = new MovieEventId("123e4567-e89b-12d3-a456-426614174000");
        Guid movieId = Guid.NewGuid();
        Guid roomId = Guid.NewGuid();
        DateTime time = new DateTime(2026, 1, 1, 16, 0, 0); // Set to 2026 at 16:00 UTC
        //int visitors = 10;
        int capacity = 100;
        //List<Booking> bookings = new List<Booking>();

        // Act
        MovieEvent movieEvent = MovieEvent.Create(id, movieId, roomId, time, /*visitors,*/ capacity /*,bookings*/);

        // Assert
        Assert.NotNull(movieEvent);
        Assert.Equal(id, movieEvent.Id);
        Assert.Equal(movieId, movieEvent.MovieId);
        Assert.Equal(roomId, movieEvent.RoomId);
        Assert.Equal(time, movieEvent.Time);
        //Assert.Equal(visitors, movieEvent.Visitors);
        Assert.Equal(capacity, movieEvent.Capacity);
        //Assert.Equal(bookings, movieEvent.Bookings);
    }

    [Fact]
    public void EnsureValidMovieEventId_InvalidId_ThrowsArgumentException()
    {
        // Arrange
        MovieEventId? invalidId = null;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidMovieEventId(invalidId!));
    }

    [Fact]
    public void EnsureValidMovieId_InvalidId_ThrowsArgumentException()
    {
        // Arrange
        Guid invalidId = Guid.Empty;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidMovieId(invalidId));
    }

    [Fact]
    public void EnsureValidRoomId_InvalidId_ThrowsArgumentException()
    {
        // Arrange
        Guid invalidId = Guid.Empty;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidRoomId(invalidId));
    }

    [Fact]
    public void EnsureValidTime_InvalidTime_ThrowsArgumentException()
    {
        // Arrange
        DateTime invalidTime = default;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidTime(invalidTime));
    }

    [Fact]
    public void EnsureValidVisitors_NegativeVisitors_ThrowsArgumentException()
    {
        // Arrange
        int invalidVisitors = -1;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidVisitors(invalidVisitors));
    }

    [Fact]
    public void EnsureValidCapacity_NonPositiveCapacity_ThrowsArgumentException()
    {
        // Arrange
        int invalidCapacity = 0;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidCapacity(invalidCapacity));
    }

    [Fact]
    public void EnsureValidBookings_NullBookings_ThrowsArgumentException()
    {
        // Arrange
        List<Booking>? invalidBookings = null;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MovieEvent.EnsureValidBookings(invalidBookings!));
    }
}

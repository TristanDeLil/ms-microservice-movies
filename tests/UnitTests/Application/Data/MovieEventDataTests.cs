using Howestprime.Movies.Application.Contracts.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UnitTests.Application.Data;

public class MovieEventDataTests
{
    [Fact]
    public void MovieEventData_ShouldSerializeAndDeserializeCorrectly()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var movieId = Guid.NewGuid();
        var eventId = Guid.NewGuid();
        var room = new RoomData
        {
            Id = roomId,
            Name = "Room A",
            Capacity = 100
        };
        var movie = new MovieData
        {
            Id = movieId,
            Title = "The Matrix",
            Description = "A computer hacker learns about the true nature of reality.",
            Year = 1999,
            Duration = 136,
            Genre = "Sci-Fi",
            AgeRating = 16,
            Actors = "Keanu Reeves, Laurence Fishburne",
            PosterUrl = "matrix-poster.jpg",
            Events = new List<MovieEventData>()
        };
        var movieEventData = new MovieEventData
        {
            Id = eventId,
            Time = DateTime.UtcNow,
            RoomId = roomId,
            MovieId = movieId,
            Capacity = 100,
            Room = room,
            Movie = movie
        };

        // Act
        var json = JsonSerializer.Serialize(movieEventData);
        var deserialized = JsonSerializer.Deserialize<MovieEventData>(json);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Equal(movieEventData.Id, deserialized.Id);
        Assert.Equal(movieEventData.Time, deserialized.Time);
        Assert.Equal(movieEventData.RoomId, deserialized.RoomId);
        Assert.Equal(movieEventData.MovieId, deserialized.MovieId);
        Assert.Equal(movieEventData.Capacity, deserialized.Capacity);

        // Assert Room properties
        Assert.NotNull(deserialized.Room);
        Assert.Equal(movieEventData.Room.Id, deserialized.Room.Id);
        Assert.Equal(movieEventData.Room.Name, deserialized.Room.Name);
        Assert.Equal(movieEventData.Room.Capacity, deserialized.Room.Capacity);

        // Assert Movie properties
        Assert.NotNull(deserialized.Movie);
        Assert.Equal(movieEventData.Movie.Id, deserialized.Movie.Id);
        Assert.Equal(movieEventData.Movie.Title, deserialized.Movie.Title);
        Assert.Equal(movieEventData.Movie.Description, deserialized.Movie.Description);
        Assert.Equal(movieEventData.Movie.Year, deserialized.Movie.Year);
        Assert.Equal(movieEventData.Movie.Duration, deserialized.Movie.Duration);
        Assert.Equal(movieEventData.Movie.Genre, deserialized.Movie.Genre);
        Assert.Equal(movieEventData.Movie.AgeRating, deserialized.Movie.AgeRating);
        Assert.Equal(movieEventData.Movie.Actors, deserialized.Movie.Actors);
        Assert.Equal(movieEventData.Movie.PosterUrl, deserialized.Movie.PosterUrl);

        // Assert Movie Events list
        Assert.NotNull(deserialized.Movie.Events);
        Assert.Empty(deserialized.Movie.Events);
    }
}

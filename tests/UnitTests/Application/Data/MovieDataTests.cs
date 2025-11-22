using Howestprime.Movies.Application.Contracts.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UnitTests.Application.Data;

public class MovieDataTests
{
    [Fact]
    public void MovieData_ShouldSerializeAndDeserializeCorrectly()
    {
        // Arrange
        var movieData = new MovieData
        {
            Id = Guid.NewGuid(),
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

        // Act
        var json = JsonSerializer.Serialize(movieData);
        var deserialized = JsonSerializer.Deserialize<MovieData>(json);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Equal(movieData.Id, deserialized.Id);
        Assert.Equal(movieData.Title, deserialized.Title);
        Assert.Equal(movieData.Description, deserialized.Description);
        Assert.Equal(movieData.Year, deserialized.Year);
        Assert.Equal(movieData.Duration, deserialized.Duration);
        Assert.Equal(movieData.Genre, deserialized.Genre);
        Assert.Equal(movieData.AgeRating, deserialized.AgeRating);
        Assert.Equal(movieData.Actors, deserialized.Actors);
        Assert.Equal(movieData.PosterUrl, deserialized.PosterUrl);
        Assert.Equal(movieData.Events, deserialized.Events);
    }
}

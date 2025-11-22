using Howestprime.Movies.Domain.Movies.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Domain.Events;

public class MovieRegisteredTests
{
    [Fact]
    public void Create_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        var movieId = Guid.NewGuid();
        var title = "The Matrix";
        var year = 1999;
        var duration = 136;
        var genre = "Sci-Fi";
        var actors = "Keanu Reeves, Laurence Fishburne";
        var ageRating = 16;
        var posterUrl = "matrix-poster.jpg";

        // Act
        var movieRegistered = MovieRegistered.Create(
            movieId,
            title,
            year,
            duration,
            genre,
            actors,
            ageRating,
            posterUrl
        );

        // Assert
        Assert.Equal(movieId, movieRegistered.MovieId);
        Assert.Equal(title, movieRegistered.Title);
        Assert.Equal(year, movieRegistered.Year);
        Assert.Equal(duration, movieRegistered.Duration);
        Assert.Equal(genre, movieRegistered.Genre);
        Assert.Equal(actors, movieRegistered.Actors);
        Assert.Equal(ageRating, movieRegistered.AgeRating);
        Assert.Equal(posterUrl, movieRegistered.PosterUrl);
    }
}

using Howestprime.Movies.Domain.Movies.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Domain.Events;

public class MovieDetailsChangesTest
{
    [Fact]
    public void Create_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        Guid movieId = Guid.NewGuid();
        string title = "Inception";
        int year = 2010;
        int duration = 148;
        string genre = "Sci-Fi";
        string actors = "Leonardo DiCaprio, Joseph Gordon-Levitt";
        int ageRating = 13;
        string poster = "inception-poster.jpg";

        // Act
        var movieDetailsChanges = MovieDetailsChanges.Create(
            movieId,
            title,
            year,
            duration,
            genre,
            actors,
            ageRating,
            poster
        );

        // Assert
        Assert.Equal(movieId, movieDetailsChanges.MovieId);
        Assert.Equal(title, movieDetailsChanges.Title);
        Assert.Equal(year, movieDetailsChanges.Year);
        Assert.Equal(duration, movieDetailsChanges.Duration);
        Assert.Equal(genre, movieDetailsChanges.Genre);
        Assert.Equal(actors, movieDetailsChanges.Actors);
        Assert.Equal(ageRating, movieDetailsChanges.AgeRating);
        Assert.Equal(poster, movieDetailsChanges.Poster);
    }
}

using Howestprime.Movies.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Domain;

public class MovieTests
{
    [Fact]
    public void Create_ValidParameters_ShouldCreateMovie()
    {
        // Arrange
        MovieId id = new MovieId("123e4567-e89b-12d3-a456-426614174000");
        string title = "Inception";
        string description = "A mind-bending thriller";
        int year = 2010;
        int duration = 148;
        string genre = "Sci-Fi";
        string actors = "Leonardo DiCaprio, Joseph Gordon-Levitt";
        int ageRating = 13;
        string posterUrl = "https://example.com/inception.jpg";

        // Act
        Movie movie = Movie.Create(id, title, description, year, duration, genre, actors, ageRating, posterUrl);

        // Assert
        Assert.NotNull(movie);
        Assert.Equal(id, movie.Id);
        Assert.Equal(title, movie.Title);
        Assert.Equal(description, movie.Description);
        Assert.Equal(year, movie.Year);
        Assert.Equal(duration, movie.Duration);
        Assert.Equal(genre, movie.Genre);
        Assert.Equal(actors, movie.Actors);
        Assert.Equal(ageRating, movie.AgeRating);
        Assert.Equal(posterUrl, movie.PosterUrl);
    }

    [Fact]
    public void EnsureValidId_InvalidId_ShouldThrowException()
    {
        // Arrange
        MovieId? invalidId = null;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Movie.EnsureValidId(invalidId!));
    }

    [Fact]
    public void EnsureValidTitle_InvalidTitle_ShouldThrowException()
    {
        // Arrange
        string invalidTitle = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Movie.EnsureValidTitle(invalidTitle));
    }

    [Fact]
    public void EnsureValidDescription_InvalidDescription_ShouldThrowException()
    {
        // Arrange
        string invalidDescription = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Movie.EnsureValidDescription(invalidDescription));
    }

    [Fact]
    public void EnsureValidYear_InvalidYear_ShouldThrowException()
    {
        // Arrange
        int invalidYear = 1800;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Movie.EnsureValidYear(invalidYear));
    }

    [Fact]
    public void EnsureValidDuration_InvalidDuration_ShouldThrowException()
    {
        // Arrange
        int invalidDuration = 0;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Movie.EnsureValidDuration(invalidDuration));
    }

    [Fact]
    public void EnsureValidGenre_InvalidGenre_ShouldThrowException()
    {
        // Arrange
        string invalidGenre = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Movie.EnsureValidGenre(invalidGenre));
    }

    [Fact]
    public void EnsureValidActors_InvalidActors_ShouldThrowException()
    {
        // Arrange
        string invalidActors = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Movie.EnsureValidActors(invalidActors));
    }

    [Fact]
    public void EnsureValidAgeRating_InvalidAgeRating_ShouldThrowException()
    {
        // Arrange
        int invalidAgeRating = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Movie.EnsureValidAgeRating(invalidAgeRating));
    }

    [Fact]
    public void EnsureValidPosterUrl_InvalidPosterUrl_ShouldThrowException()
    {
        // Arrange
        string invalidPosterUrl = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Movie.EnsureValidPosterUrl(invalidPosterUrl));
    }
}

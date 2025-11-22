using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Application.Movies;
using Howestprime.Movies.Domain.Movies;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Application;

public class FindMovieByIdTests
{
    private readonly Mock<IMovieByIdQuery> _mockMovieByIdQuery;
    private readonly FindMovieById _findMovieById;

    public FindMovieByIdTests()
    {
        _mockMovieByIdQuery = new Mock<IMovieByIdQuery>();
        _findMovieById = new FindMovieById(_mockMovieByIdQuery.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnMovieData_WhenMovieExists()
    {
        // Arrange
        var movieId = new MovieId("550e8400-e29b-41d4-a716-446655440000"); // Use a valid GUID string
        var expectedMovieData = new MovieData
        {
            Id = Guid.Parse("550e8400-e29b-41d4-a716-446655440000"), // Match the GUID used in MovieId
            Title = "Test Movie",
            Description = "A test movie description",
            Year = 2023,
            Duration = 120,
            Genre = "Action",
            AgeRating = 13,
            Actors = "Actor 1, Actor 2",
            PosterUrl = "http://example.com/poster.jpg",
            Events = new List<MovieEventData>()
        };

        _mockMovieByIdQuery
            .Setup(query => query.Fetch(movieId))
            .ReturnsAsync(expectedMovieData);

        var input = new FindMovieByIdInput(movieId);

        // Act
        var result = await _findMovieById.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedMovieData.Id, result.Id);
        Assert.Equal(expectedMovieData.Title, result.Title);
        Assert.Equal(expectedMovieData.Description, result.Description);
        Assert.Equal(expectedMovieData.Year, result.Year);
        Assert.Equal(expectedMovieData.Duration, result.Duration);
        Assert.Equal(expectedMovieData.Genre, result.Genre);
        Assert.Equal(expectedMovieData.AgeRating, result.AgeRating);
        Assert.Equal(expectedMovieData.Actors, result.Actors);
        Assert.Equal(expectedMovieData.PosterUrl, result.PosterUrl);
        Assert.Equal(expectedMovieData.Events, result.Events);
    }

    [Fact]
    public async Task Execute_ShouldReturnNull_WhenMovieDoesNotExist()
    {
        // Arrange
        var movieId = new MovieId("550e8400-e29b-41d4-a716-446655440001"); // Use a valid GUID string

        _mockMovieByIdQuery
            .Setup(query => query.Fetch(movieId))
            .ReturnsAsync((MovieData?)null);

        var input = new FindMovieByIdInput(movieId);

        // Act
        var result = await _findMovieById.Execute(input);

        // Assert
        Assert.Null(result);
    }
}

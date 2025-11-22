using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Application.Movies;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Application;

public class FindMovieByFiltersTests
{
    private readonly Mock<IAllMoviesQuery> _mockAllMoviesQuery;
    private readonly FindMoviesByFilters _findMoviesByFilters;

    public FindMovieByFiltersTests()
    {
        _mockAllMoviesQuery = new Mock<IAllMoviesQuery>();
        _findMoviesByFilters = new FindMoviesByFilters(_mockAllMoviesQuery.Object);
    }

    [Fact]
    public async Task TestFilters()
    {
        // Arrange
        var input = new FindMoviesByFiltersInput("Inception", "Sci-Fi");

        Expression<Func<MovieData, bool>>? capturedExpression = null;

        _mockAllMoviesQuery
            .Setup(q => q.Fetch(It.IsAny<Expression<Func<MovieData, bool>>>()))
            .Callback<Expression<Func<MovieData, bool>>>(expr => capturedExpression = expr)
            .ReturnsAsync(new List<MovieData>());

        // Act
        await _findMoviesByFilters.Execute(input);

        // Assert
        Assert.NotNull(capturedExpression);

        var testMovie = new MovieData
        {
            Title = "Inception",
            Genre = "Sci-Fi",
            Description = "",
            Year = 2010,
            Duration = 120,
            AgeRating = 13,
            Actors = "",
            PosterUrl = "",
            Id = Guid.NewGuid(),
            Events = new List<MovieEventData>()
        };

        var matches = capturedExpression.Compile()(testMovie);
        Assert.True(matches);
    }

    [Fact]
    public async Task Execute_ShouldReturnEmptyList_WhenNoMoviesMatchFilters()
    {
        // Arrange
        var input = new FindMoviesByFiltersInput("Nonexistent Movie", "Unknown Genre");

        _mockAllMoviesQuery
            .Setup(q => q.Fetch(It.IsAny<Expression<Func<MovieData, bool>>>()))
            .ReturnsAsync(new List<MovieData>());

        // Act
        var result = await _findMoviesByFilters.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Execute_ShouldThrowException_WhenQueryThrowsException()
    {
        // Arrange
        var input = new FindMoviesByFiltersInput("Inception", "Sci-Fi");

        _mockAllMoviesQuery
            .Setup(q => q.Fetch(It.IsAny<Expression<Func<MovieData, bool>>>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _findMoviesByFilters.Execute(input));
        Assert.Equal("Database error", exception.Message);
    }
}

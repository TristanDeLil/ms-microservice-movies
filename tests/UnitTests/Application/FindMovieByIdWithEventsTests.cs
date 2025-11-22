using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Application.Movies;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Movies;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Application;

public class FindMovieByIdWithEventsTests
{
    private readonly Mock<IFindMovieByIdWithEventsQuery> _findMovieByIdWithEventsQueryMock;
    private readonly Mock<IMovieRepository> _movieRepositoryMock;
    private readonly FindMovieByIdWithEvents _useCase;

    public FindMovieByIdWithEventsTests()
    {
        _findMovieByIdWithEventsQueryMock = new Mock<IFindMovieByIdWithEventsQuery>();
        _movieRepositoryMock = new Mock<IMovieRepository>();
        _useCase = new FindMovieByIdWithEvents(_findMovieByIdWithEventsQueryMock.Object, _movieRepositoryMock.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnMovieData_WhenMovieExists()
    {
        // Arrange
        var movieId = new MovieId(Guid.NewGuid().ToString());
        var input = new FindMovieByIdWithEventsInput(movieId.Value);

        var movie = Movie.Create(

            movieId,
            "Test Movie",
            "Test Description",
            2023,
            120,
            "Action",
            "Actor1, Actor2",
            16,
            "http://example.com/poster.jpg"
        );

        var movieEvents = new List<MovieEventData>
        {
            new MovieEventData
            {
                Id = Guid.NewGuid(),
                Time = DateTime.Now.AddDays(1),
                RoomId = Guid.NewGuid(),
                MovieId = Guid.NewGuid(),
                Capacity = 100,
                Room = new RoomData { Id = Guid.NewGuid(), Name = "Test Room", Capacity = 100 },
                Movie = new MovieData
                {
                    Id = Guid.NewGuid(),
                    Title = "Test Movie",
                    Description = "Test Description",
                    Year = 2023,
                    Duration = 120,
                    Genre = "Action",
                    AgeRating = 16,
                    Actors = "Actor1, Actor2",
                    PosterUrl = "http://example.com/poster.jpg",
                    Events = new List<MovieEventData>()
                }
            },
            new MovieEventData
            {
                Id = Guid.NewGuid(),
                Time = DateTime.Now.AddDays(15), // Outside the 14-day range
                RoomId = Guid.NewGuid(),
                MovieId = Guid.NewGuid(),
                Capacity = 100,
                Room = new RoomData { Id = Guid.NewGuid(), Name = "Test Room 2", Capacity = 200 },
                Movie = new MovieData
                { 
                    Id = Guid.NewGuid(),
                    Title = "Placeholder Title",
                    Description = "Placeholder Description",
                    Year = 2023,
                    Duration = 120,
                    Genre = "Placeholder Genre",
                    AgeRating = 0,
                    Actors = "Placeholder Actors",
                    PosterUrl = "http://example.com/placeholder.jpg",
                    Events = new List<MovieEventData>()
                }
            }
        };

        _movieRepositoryMock
            .Setup(repo => repo.ById(movieId))
            .ReturnsAsync(movie);

        _findMovieByIdWithEventsQueryMock
            .Setup(query => query.Fetch(movieId))
            .ReturnsAsync(movieEvents);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(movie.Id.Value, result.Id.ToString());
        Assert.Equal(movie.Title, result.Title);
        Assert.Single(result.Events); // Only one event is within the 14-day range
    }

    [Fact]
    public async Task Execute_ShouldThrowArgumentException_WhenMovieDoesNotExist()
    {
        // Arrange
        var movieId = new MovieId(Guid.NewGuid().ToString());
        var input = new FindMovieByIdWithEventsInput(movieId.Value);

        _movieRepositoryMock
            .Setup(repo => repo.ById(movieId))
            .ReturnsAsync((Movie)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
        Assert.Equal($"Movie with id {movieId.Value} not found", exception.Message);
    }

    [Fact]
    public async Task Execute_ShouldReturnEmptyEvents_WhenNoEventsWithin14Days()
    {
        // Arrange
        var movieId = new MovieId(Guid.NewGuid().ToString());
        var input = new FindMovieByIdWithEventsInput(movieId.Value);

        var movie = Movie.Create(
            
            movieId,
            "Test Movie",
            "Test Description",
            2023,
            120,
            "Action",
            "Actor1, Actor2",
            16,
            "http://example.com/poster.jpg"
        );

        var movieEvents = new List<MovieEventData>
        {
            new MovieEventData
            {
                Id = Guid.NewGuid(),
                Time = DateTime.Now.AddDays(15), // Outside the 14-day range
                RoomId = Guid.NewGuid(),
                MovieId = Guid.NewGuid(),
                Capacity = 100,
                Room = new RoomData
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Room",
                    Capacity = 100
                },
                Movie = new MovieData
                {
                    Id = Guid.NewGuid(),
                    Title = "Test Movie",
                    Description = "Test Description",
                    Year = 2023,
                    Duration = 120,
                    Genre = "Action",
                    AgeRating = 16,
                    Actors = "Actor1, Actor2",
                    PosterUrl = "http://example.com/poster.jpg",
                    Events = new List<MovieEventData>()
                }
            }
        };

        _movieRepositoryMock
            .Setup(repo => repo.ById(movieId))
            .ReturnsAsync(movie);

        _findMovieByIdWithEventsQueryMock
            .Setup(query => query.Fetch(movieId))
            .ReturnsAsync(movieEvents);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Events); // No events within the 14-day range
    }
}


using Domaincrafters.Application;
using Howestprime.Movies.Application.MovieEvents;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Movies;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Application;

public class ScheduleMovieEventTests
{
    private readonly Mock<IMovieEventRepository> _movieEventRepositoryMock = new();
    private readonly Mock<IMovieRepository> _movieRepositoryMock = new();
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ILogger<ScheduleMovieEvent>> _loggerMock = new();

    private readonly ScheduleMovieEvent _useCase;

    public ScheduleMovieEventTests()
    {
        _useCase = new ScheduleMovieEvent(
            _movieEventRepositoryMock.Object,
            _movieRepositoryMock.Object,
            _roomRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task Execute_ShouldReturnMovieEventId_WhenMovieAndRoomExist()
    {
        // Arrange
        var input = new ScheduleMovieEventInput(
            Guid.NewGuid(),
            new TimeOnly(15, 0),
            new DateOnly(2026, 10, 1),
            Guid.NewGuid()
        );
        var movieId = new MovieId(input.MovieId.ToString());
        var roomId = new RoomId(input.RoomId.ToString());

        _movieRepositoryMock.Setup(m => m.ById(movieId)).ReturnsAsync(Movie.Create(
            movieId,
            "Test Movie",
            "Test Description",
            2023,
            120,
            "Action",
            "Actor1, Actor2",
            13,
            "https://example.com/poster.jpg"
        ));
        _roomRepositoryMock.Setup(r => r.ById(roomId)).ReturnsAsync(Room.Create(roomId, "Test Room", 100));

        // Act
        var result = await _useCase.Execute(input);
        // Assert
        Assert.NotNull(result);
    }
}

using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Application.MovieEvents;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Application;

public class FindMovieEventsForMonthTests
{
    private readonly Mock<IAllMovieEventsQuery> _mockQuery;
    private readonly FindMovieEventsForMonth _useCase;

    public FindMovieEventsForMonthTests()
    {
        _mockQuery = new Mock<IAllMovieEventsQuery>();
        _useCase = new FindMovieEventsForMonth(_mockQuery.Object);
    }
    //write test for FindMovieEvents
    [Fact]
    public async Task Execute_ShouldReturnMovieEvents_WhenEventsExistForGivenMonthAndYear()
    {
        // Arrange
        var input = new FindMovieEventsForMonthInput(5, 2023);
        var expectedEvents = new List<MovieEventData>
        {
            new MovieEventData
            {
                Id = Guid.NewGuid(),
                Time = new DateTime(2023, 5, 15, 18, 0, 0),
                RoomId = Guid.NewGuid(),
                MovieId = Guid.NewGuid(),
                Capacity = 100,
                Room = new RoomData { Id = Guid.NewGuid(), Name = "Room 1", Capacity = 100 },
                Movie = new MovieData
                {
                    Id = Guid.NewGuid(),
                    Title = "Test Movie",
                    Description = "Test Description",
                    Year = 2023,
                    Duration = 120,
                    Genre = "Action",
                    AgeRating = 13,
                    Actors = "Actor 1, Actor 2",
                    PosterUrl = "http://example.com/poster.jpg",
                    Events = new List<MovieEventData>()
                }
            }
        };

        _mockQuery
            .Setup(q => q.Fetch(It.IsAny<Expression<Func<MovieEventData, bool>>>()))
            .ReturnsAsync(expectedEvents);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEvents.Count, result.Count);
        Assert.Equal(expectedEvents[0].Id, result[0].Id);
        _mockQuery.Verify(q => q.Fetch(It.IsAny<Expression<Func<MovieEventData, bool>>>()), Times.Once);
    }
}

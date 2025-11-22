using Domaincrafters.Application;
using Howestprime.Movies.Application.Movies;
using Howestprime.Movies.Domain.Movies;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTests.Shared;

namespace UnitTests.Application;

public class RegisterMovieTests
{
    private readonly Mock<IMovieRepository> _movieRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILogger<RegisterMovie>> _loggerMock;
    private readonly RegisterMovie _registerMovie;

    public RegisterMovieTests()
    {
        _movieRepositoryMock = new Mock<IMovieRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<RegisterMovie>>();
        _registerMovie = new RegisterMovie(
            _movieRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task Execute_Should_SaveMovie()
    {
        // Arrange
        var input = new RegisterMovieInput(
            "Inception",
            "A mind-bending thriller",
            2010,
            148,
            "Sci-Fi",
            "Leonardo DiCaprio, Joseph Gordon-Levitt",
            13,
            "https://example.com/poster.jpg"
        );

        // Act
        await _registerMovie.Execute(input);

        // Assert
        _movieRepositoryMock.Verify(repo => repo.Save(It.IsAny<Movie>()), Times.Once);
    }

    [Fact]
    public async Task Execute_Should_CommitUnitOfWork()
    {
        // Arrange  
        var input = new RegisterMovieInput(
            "Inception",
            "A mind-bending thriller",
            2010,
            148,
            "Sci-Fi",
            "Leonardo DiCaprio, Joseph Gordon-Levitt",
            13,
            "https://example.com/poster.jpg"
        );

        // Act  
        await _registerMovie.Execute(input);

        // Assert  
        _unitOfWorkMock.Verify(uow => uow.Do(null), Times.Once);
    }

    [Fact]
    public async Task Execute_Should_ReturnMovieId()
    {
        // Arrange
        var input = new RegisterMovieInput(
            "Inception",
            "A mind-bending thriller",
            2010,
            148,
            "Sci-Fi",
            "Leonardo DiCaprio, Joseph Gordon-Levitt",
            13,
            "https://example.com/poster.jpg"
        );

        // Act
        var result = await _registerMovie.Execute(input);

        // Assert
        Assert.False(string.IsNullOrEmpty(result));
    }
}

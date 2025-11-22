using Domaincrafters.Application;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Domain.Movies.Events;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Movies;

public sealed record RegisterMovieInput(
    string title,
    string description,
    int Year,
    int duration,
    string genre,
    string actors,
    int ageRating,
    string posterUrl
);

public sealed class RegisterMovie(
    IMovieRepository movieRepository,
    IUnitOfWork unitOfWork,
    ILogger<RegisterMovie> logger
) : IUseCase<RegisterMovieInput, Task<string>>
{
    private readonly IMovieRepository _movieRepository = movieRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<RegisterMovie> _logger = logger;

    public async Task<string> Execute(RegisterMovieInput input)
    {
        Movie movie = Movie.Create(
            new MovieId(),
            input.title,
            input.description,
            input.Year,
            input.duration,
            input.genre,
            input.actors,
            input.ageRating,
            input.posterUrl
        );

        await _movieRepository.Save(movie);

        await _unitOfWork.Do();

        _logger.LogInformation("Movie {movieId} registered",movie.Id);

        return movie.Id.ToString();
    }
}

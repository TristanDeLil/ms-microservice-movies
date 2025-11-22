using Domaincrafters.Application;
using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Domain.Movies.Events;
using Microsoft.FSharp.Data.UnitSystems.SI.UnitNames;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Movies;

public sealed record ChangeMovieDetailsInput(
    Guid movieId,
    string title,
    string description,
    int year,
    int duration,
    string genre,
    string actors,
    int ageRating,
    string posterUrl
);
public class ChangeMovieDetails(IMovieRepository movieRepository, IUnitOfWork unitOfWork)
    : IUseCase<ChangeMovieDetailsInput, Task<string>>
{
    private readonly IMovieRepository _movieRepository = movieRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<string> Execute(ChangeMovieDetailsInput input)
    {
        Movie updatedMovie = Movie.Create(
            new MovieId(input.movieId.ToString()),
            input.title,
            input.description,
            input.year,
            input.duration,
            input.genre,
            input.actors,
            input.ageRating,
            input.posterUrl
        );
        await _movieRepository.Remove(updatedMovie);
        await _unitOfWork.Do();
        await _movieRepository.Save(updatedMovie);
        await _unitOfWork.Do();
        //trigger movie changed event
        DomainEventPublisher.Instance.Publish(
            MovieDetailsChanges.Create(
                Guid.Parse(updatedMovie.Id.Value),
                updatedMovie.Title,
                updatedMovie.Description,
                updatedMovie.Year,
                updatedMovie.Duration,
                updatedMovie.Genre,
                updatedMovie.Actors,
                updatedMovie.AgeRating,
                updatedMovie.PosterUrl
            ));
        return updatedMovie.Id.ToString();
    }
}

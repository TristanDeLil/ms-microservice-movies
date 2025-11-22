using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Data.Filters;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Movies;

public sealed record FindMovieByIdWithEventsInput(
    string Id
);

public class FindMovieByIdWithEvents(
   IFindMovieByIdWithEventsQuery findMovieByIdWithEventsQuery,
   IMovieRepository movieRepository
   ) : IUseCase<FindMovieByIdWithEventsInput, Task<MovieData>>
{
    private readonly IFindMovieByIdWithEventsQuery _findMovieByIdWithEventsQuery = findMovieByIdWithEventsQuery;
    private readonly IMovieRepository _movieRepository = movieRepository;

    public async Task<MovieData> Execute(FindMovieByIdWithEventsInput input)
    {
        Movie data = (await _movieRepository.ById(new MovieId(input.Id)))
            .OrElseThrow(() => new ArgumentException($"Movie with id {input.Id} not found"));

        IReadOnlyList<MovieEventData> movieEvents = await _findMovieByIdWithEventsQuery.Fetch(new MovieId(input.Id));
        //check if movieEvents are within the next 14 days
        movieEvents = movieEvents.Where(x => x.Time > DateTime.Now && x.Time < DateTime.Now.AddDays(14)).ToList();

        MovieData movieData = new MovieData
        {
            Id = Guid.Parse(data.Id.Value),
            Title = data.Title,
            Description = data.Description,
            Year = data.Year,
            Duration = data.Duration,
            Genre = data.Genre,
            Actors = data.Actors,
            AgeRating = data.AgeRating,
            PosterUrl = data.PosterUrl,
            Events = movieEvents.ToList()
        };

        return movieData;
    }
}

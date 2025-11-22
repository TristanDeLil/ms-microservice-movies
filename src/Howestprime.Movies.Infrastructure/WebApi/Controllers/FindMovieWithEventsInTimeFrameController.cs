using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.MovieEvents;
using Howestprime.Movies.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers;

public sealed class FindMovieWithEventsInTimeFrameController
{
    public static async Task<Results<Ok<List<FilteredMovieWithEventsResponse>>, BadRequest>> Invoke(
      [AsParameters] AllMovieEventsParameters parameters,
      [FromServices] IUseCase<FindMovieWithEventsInTimeFrameInput, Task<IReadOnlyList<MovieEventData>>> allMoviesWithEvents
    )
    {
        FindMovieWithEventsInTimeFrameInput input = new FindMovieWithEventsInTimeFrameInput(
            parameters.Title ?? string.Empty,
            parameters.Genre ?? string.Empty
        );

        IReadOnlyList<MovieEventData> filteredMovieEvents = await allMoviesWithEvents.Execute(input);

        if (filteredMovieEvents.Count > 0)
        {
            var movies = filteredMovieEvents
                .GroupBy(e => e.Movie.Id)
                .Select(g =>
                {
                    var firstEvent = g.First();
                    return new FilteredMovieWithEventsResponse
                    {
                        Id = firstEvent.Movie.Id,
                        Title = firstEvent.Movie.Title,
                        Genre = firstEvent.Movie.Genre,
                        Description = firstEvent.Movie.Description,
                        Year = firstEvent.Movie.Year,
                        Duration = firstEvent.Movie.Duration,
                        Actors = firstEvent.Movie.Actors,
                        AgeRating = firstEvent.Movie.AgeRating,
                        PosterUrl = firstEvent.Movie.PosterUrl,
                        Events = g.Select(ev => new FilteredMovieEventResponse
                        {
                            Id = ev.Id,
                            Room = ev.Room,
                            Time = ev.Time,
                            MovieId = ev.MovieId,
                            Capacity = ev.Capacity
                        }).ToList()
                    };
                })
                .ToList();

            return TypedResults.Ok(movies);
        }

        return TypedResults.BadRequest();
    }
}
    public sealed record AllMovieEventsParameters{
    public string? Title { get; init; }
    public string? Genre { get; init; }
}
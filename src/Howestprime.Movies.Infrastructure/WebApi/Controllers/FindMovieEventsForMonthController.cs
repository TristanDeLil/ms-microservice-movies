using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.MovieEvents;
using Howestprime.Movies.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers;

public sealed class FindMovieEventsForMonthController
{
    public static async Task<Results<Ok<IReadOnlyList<MovieEventResponse>>, BadRequest>> Invoke(
        [AsParameters] FindMovieEventsForMonthParameters parameters,
        [FromServices] IUseCase<FindMovieEventsForMonthInput, Task<IReadOnlyList<MovieEventData>>> findMovieEventsForMonth
    )
    {
        FindMovieEventsForMonthInput input = new FindMovieEventsForMonthInput(
            parameters.month,
            parameters.year
        );

        IReadOnlyList<MovieEventData> movieEvents = await findMovieEventsForMonth.Execute(input);

        IReadOnlyList<MovieEventResponse> response = movieEvents
        .Select(e => new MovieEventResponse
        {
            Id = e.Id,
            Time = e.Time,
            Capacity = e.Capacity,
            Room = e.Room,
            Movie = e.Movie
        })
        .ToList();

        return response.Count > 0
            ? TypedResults.Ok(response)
            : TypedResults.BadRequest();
    }
}
public sealed record FindMovieEventsForMonthParameters(
   int month,
   int year
);

using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Movies;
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

public class FindMovieByIdWithEventsController
{ 
    public static async Task<Results<Ok<MovieData>, BadRequest>> Invoke(
        [FromRoute] Guid id,
        [FromServices] IUseCase<FindMovieByIdWithEventsInput, Task<MovieData>> findMovieByIdWithEvents
    )
    {
        FindMovieByIdWithEventsInput input = new FindMovieByIdWithEventsInput(
            id.ToString()
        );
        MovieData movie = await findMovieByIdWithEvents.Execute(input);
        return movie is not null
            ? TypedResults.Ok(movie)
            : TypedResults.BadRequest();
    }
}

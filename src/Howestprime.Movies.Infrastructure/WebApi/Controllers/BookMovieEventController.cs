using Domaincrafters.Application;
using Howestprime.Movies.Application.MovieEvents;
using Howestprime.Movies.Domain.Bookings;
using Howestprime.Movies.Domain.MovieEvents;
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

public sealed class BookMovieEventController
{
    public static async Task<Results<Created<string>, BadRequest>> Invoke(
        [FromRoute] Guid movieEventId,
        [FromBody] BookMovieEventBody body,
        [FromServices] IUseCase<BookMovieEventInput, Task<string>> bookMovieEvent
    )
    {
        BookMovieEventInput input = new BookMovieEventInput(
            movieEventId,
            body.StandardVisitors,
            body.DiscountVisitors
        );
        try
        {
            string bookingId = await bookMovieEvent.Execute(input);
            return TypedResults.Created($"/api/movie-events/{movieEventId}/{bookingId}", bookingId);
        }
        catch (Exception E)
        {
            Console.WriteLine(E.Message);
            return TypedResults.BadRequest();
        }
    }
}

public sealed record BookMovieEventBody(
    [Required]
    int StandardVisitors,
    [Required]
    int DiscountVisitors
);

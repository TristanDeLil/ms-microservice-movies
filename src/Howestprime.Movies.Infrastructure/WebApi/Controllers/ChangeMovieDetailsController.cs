using Domaincrafters.Application;
using Howestprime.Movies.Application.Movies;
using Howestprime.Movies.Domain.Movies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers;

public class ChangeMovieDetailsController
{
    public static async Task<IResult> Invoke(
        [FromRoute] Guid movieId,
        [FromBody] ChangeMovieDetailsBody body,
        [FromServices] IUseCase<ChangeMovieDetailsInput, Task<string>> changeMovieDetails
    )
    {
        ChangeMovieDetailsInput input = new ChangeMovieDetailsInput(
            movieId,
            body.Title,
            body.Description,
            body.Year,
            body.Duration,
            body.Genre,
            body.Actors,
            body.AgeRating,
            body.PosterUrl
        );
        try
        {
            string resultMovieId = await changeMovieDetails.Execute(input);
            return TypedResults.Ok(resultMovieId);
        }
        catch (Exception)
        {
            return TypedResults.BadRequest();
        }
    }
    public sealed record ChangeMovieDetailsBody
    {
        public required string Title { get; init; }
        public required string Description { get; init; }
        public required int Year { get; init; }
        public required int Duration { get; init; }
        public required string Genre { get; init; }
        public required string Actors { get; init; }
        public required int AgeRating { get; init; }
        public required string PosterUrl { get; init; }
    }
}

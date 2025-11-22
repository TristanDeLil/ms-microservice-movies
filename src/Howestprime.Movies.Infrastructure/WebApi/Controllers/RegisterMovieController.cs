using Domaincrafters.Application;
using Howestprime.Movies.Application.Movies;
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

public sealed class RegisterMovieController
{
    public static async Task<Results<Created<string>, BadRequest>> Invoke(
     [FromBody] RegisterMovieBody body,
     [FromServices] IUseCase<RegisterMovieInput, Task<string>> registerMovie
 )
    {
        RegisterMovieInput input = new RegisterMovieInput(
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
            string movieId = await registerMovie.Execute(input);
            return TypedResults.Created($"/api/movies/{movieId}", movieId);
        }
        catch (Exception)
        {
            return TypedResults.BadRequest();
        }
    }

    public sealed record RegisterMovieBody
    {
        [Required]
        public required string Title { get; init; }
        [Required]
        public required string Description { get; init; }
        [Required]
        public required int Year { get; init; }
        [Required]
        public required int Duration { get; init; }
        [Required]
        public required string Genre { get; init; }
        [Required]
        public required string Actors { get; init; }
        [Required]
        public required int AgeRating { get; init; }
        [Required]
        public required string PosterUrl { get; init; }
    }
}

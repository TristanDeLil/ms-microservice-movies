using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Movies;
using Howestprime.Movies.Domain.Movies;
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

public class FindMovieByIdController
{
    public static async Task<Results<Ok<MovieResponse>, BadRequest>> Invoke(
        [FromRoute] Guid id,
        [FromServices] IUseCase<FindMovieByIdInput, Task<MovieData?>> findMovieById
    )
    {
        //validate the id
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(new FindMovieByIdParameters { Id = new MovieId(id.ToString()) });
        if (!Validator.TryValidateObject(validationContext.ObjectInstance, validationContext, validationResults, true))
        {
            return TypedResults.BadRequest(); // Return BadRequest if validation fails
        }

        FindMovieByIdInput input = new FindMovieByIdInput(
            new MovieId(id.ToString())
        );
        MovieData? movie = await findMovieById.Execute(input);
        return movie is not null
            ? TypedResults.Ok(BuildResponse(movie))
            : TypedResults.BadRequest();
    }

    public sealed record FindMovieByIdParameters
    {
        [Required]
        public required MovieId Id { get; init; }
    }

    private static MovieResponse BuildResponse(MovieData movie)
    {
        return new MovieResponse(
            movie.Id,
            movie.Title,
            movie.Description,
            movie.Year,
            movie.Duration,
            movie.Genre,
            movie.Actors,
            movie.AgeRating,
            movie.PosterUrl
        );
    }
}

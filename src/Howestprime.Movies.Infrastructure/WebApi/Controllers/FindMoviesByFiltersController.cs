using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Movies;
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

public sealed class FindMoviesByFiltersController
{
    // Webapi endpoint: GET /api/movies  
    public static async Task<Results<Ok<AllMovies>, BadRequest>> Invoke(
        [AsParameters] AllMoviesParameters parameters,
        [FromServices] IUseCase<FindMoviesByFiltersInput, Task<IReadOnlyList<MovieData>>> allMovies,
        [FromHeader(Name = "x-user-role")] string userRole
    )
    {
        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(parameters, new ValidationContext(parameters), validationResults, true))
        {
            return TypedResults.BadRequest(); // Return BadRequest if validation fails
        }
        // Check the user's role from the header
        if (string.Equals(userRole, "customer", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Customers are not allowed to access this endpoint.");
        }

        if (string.Equals(userRole, "manager", StringComparison.OrdinalIgnoreCase))
        {
            //check validation


            // Managers should receive the filtered movie catalog
            FindMoviesByFiltersInput input = new FindMoviesByFiltersInput(
                parameters.Title ?? string.Empty,
                parameters.Genre ?? string.Empty
            );

            IReadOnlyList<MovieData> filteredMovies = await allMovies.Execute(input);

            return filteredMovies.Count > 0
                ? TypedResults.Ok(BuildResponse(filteredMovies))
                : TypedResults.BadRequest(); // Return empty list
        }

        // Default behavior for other roles
        return TypedResults.BadRequest();
    }

    private static AllMovies BuildResponse(IReadOnlyList<MovieData> movies)
    {
        return new AllMovies(movies.Select(m => new MovieResponse(
            m.Id,
            m.Title,
            m.Description,
            m.Year,
            m.Duration,
            m.Genre,
            m.Actors,
            m.AgeRating,
            m.PosterUrl
        )));
    }

    public sealed record AllMoviesParameters
    {
        public string? Title { get; init; }   
        public string? Genre { get; init; }
    }
}

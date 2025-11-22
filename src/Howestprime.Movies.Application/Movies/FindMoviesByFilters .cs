using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Data.Filters;
using Howestprime.Movies.Application.Contracts.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Movies;

public sealed record FindMoviesByFiltersInput(
    string Title,
    string Genre
);

public class FindMoviesByFilters(
    IAllMoviesQuery findMoviesByFilterQuery
    ) : IUseCase<FindMoviesByFiltersInput, Task<IReadOnlyList<MovieData>>>
{
    private readonly IAllMoviesQuery _findMoviesByFilterQuery = findMoviesByFilterQuery;

    public async Task<IReadOnlyList<MovieData>> Execute(FindMoviesByFiltersInput input)
    {
        return await _findMoviesByFilterQuery.Fetch(
            MovieDataExpressions.TitleContainsAndGenreEquals(input.Title, input.Genre)
        );
    }
}

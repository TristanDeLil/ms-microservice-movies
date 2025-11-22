using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Movies;

public sealed record FindMovieByIdInput(
    MovieId Id
);

public class FindMovieById(IMovieByIdQuery findMovieByIdQuery) : IUseCase<FindMovieByIdInput, Task<MovieData?>>
{
    private readonly IMovieByIdQuery _findMovieByIdQuery = findMovieByIdQuery;
    public async Task<MovieData?> Execute(FindMovieByIdInput input)
    {
        return await _findMovieByIdQuery.Fetch(input.Id);
    }
}

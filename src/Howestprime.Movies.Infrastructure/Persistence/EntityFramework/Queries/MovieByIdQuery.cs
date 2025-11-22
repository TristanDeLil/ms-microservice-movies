using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class MovieByIdQuery(QueryContextBase context) : IMovieByIdQuery
{
    private readonly QueryContextBase _context = context;

    public async Task<MovieData?> Fetch(MovieId id)
    {
        Guid movieGuid = Guid.Parse(id.Value); // Convert MovieId to Guid
        return await _context.Movies.Where(m => m.Id == movieGuid).FirstOrDefaultAsync();
    }
}

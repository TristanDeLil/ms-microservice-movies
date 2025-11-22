using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Queries
{
    public class FindMovieByIdWithEventsQuery(QueryContextBase context) : IFindMovieByIdWithEventsQuery
    {
        private readonly QueryContextBase _context = context;

        public async Task<IReadOnlyList<MovieEventData>> Fetch(MovieId id)
        {
            Guid movieGuid = Guid.Parse(id.Value); // Convert string to Guid  
            return await _context.MovieEvents
                .Where(m => m.MovieId == movieGuid)
                .ToListAsync();
        }
    }
}

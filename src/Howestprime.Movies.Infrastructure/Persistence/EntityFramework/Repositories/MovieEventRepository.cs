using Aornis;
using Howestprime.Movies.Domain.Bookings;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class MovieEventRepository(DomainContextBase context) : IMovieEventRepository
{
    private readonly DomainContextBase _context = context;
    public Task<Optional<MovieEvent>> ById(MovieEventId id)
    {
        return _context.MovieEvents
            .FirstOrDefaultAsync(m => m.Id == id)
            .ContinueWith(task => Optional.Of(task.Result));
    }

    public Task Remove(MovieEvent entity)
    {
        _context.MovieEvents.Remove(entity);
        return Task.CompletedTask;
    }

    public Task Save(MovieEvent entity)
    {
        return ById(entity.Id)
            .IfPresentAsync(m => _context.MovieEvents.Update(m))
            .IfNotPresentAsync(async () => await _context.MovieEvents.AddAsync(entity));
    }
}

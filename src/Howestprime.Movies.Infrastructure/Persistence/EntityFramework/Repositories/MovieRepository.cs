using Aornis;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class MovieRepository(DomainContextBase context) : IMovieRepository
{
    private readonly DomainContextBase _context = context;
    public Task<Optional<Movie>> ById(MovieId id)
    {
        return _context.Movies.FirstOrDefaultAsync(m => m.Id == id)
            .ContinueWith(task => Optional.Of(task.Result));
    }

    public Task Remove(Movie entity)
    {
        _context.Movies.Remove(entity);
        return Task.CompletedTask;
    }

    public Task Save(Movie entity)
    {
        return ById(entity.Id)
            .IfPresentAsync(m => _context.Movies.Update(m))
            .IfNotPresentAsync(async () => await _context.Movies.AddAsync(entity));
    }
}

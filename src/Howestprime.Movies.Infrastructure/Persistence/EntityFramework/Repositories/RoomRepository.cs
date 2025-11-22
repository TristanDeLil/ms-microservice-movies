using Aornis;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class RoomRepository(DomainContextBase context) : IRoomRepository
{
    public readonly DomainContextBase _context = context;
    public Task<Optional<Room>> ById(RoomId id)
    {
        return _context.Rooms
            .FirstOrDefaultAsync(m => m.Id == id)
            .ContinueWith(task => Optional.Of(task.Result));
    }

    public Task Remove(Room entity)
    {
        _context.Rooms.Remove(entity);
        return Task.CompletedTask;
    }

    public Task Save(Room entity)
    {
        return ById(entity.Id)
            .IfPresentAsync(m => _context.Rooms.Update(m))
            .IfNotPresentAsync(async () => await _context.Rooms.AddAsync(entity));
    }
}

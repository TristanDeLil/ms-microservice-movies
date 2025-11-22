using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Queries
{
    public sealed class RoomByIdQuery(QueryContextBase context) : IRoomByIdQuery
    {
        private readonly QueryContextBase _context = context;
        public async Task<RoomData?> Fetch(RoomId id)
        {
            Guid roomGuid = Guid.Parse(id.Value); // Convert RoomId to Guid
            return await _context.Rooms.Where(r => r.Id == roomGuid).FirstOrDefaultAsync();
        }
    }
}

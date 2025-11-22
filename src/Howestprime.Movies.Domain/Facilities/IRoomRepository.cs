using Domaincrafters.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Facilities;

public interface IRoomRepository : IRepository<Room, RoomId>
{
}

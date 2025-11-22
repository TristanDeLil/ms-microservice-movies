using Domaincrafters.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Contracts.Data
{
    public sealed record RoomData
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required int Capacity { get; init; }
    }
}

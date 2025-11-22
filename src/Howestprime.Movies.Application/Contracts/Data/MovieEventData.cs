using Domaincrafters.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Contracts.Data
{
    public sealed record MovieEventData
    {
        public required Guid Id { get; init; }
        public required DateTime Time { get; init; }
        public required Guid RoomId { get; init; }
        public required Guid MovieId { get; init; }
        public required int Capacity { get; init; }
        public required RoomData Room { get; init; }
        public required MovieData Movie { get; init; }
    }
}

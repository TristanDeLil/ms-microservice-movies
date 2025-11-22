using Howestprime.Movies.Application.Contracts.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers.Responses
{
    public sealed record MovieEventResponse
    {
        public required Guid Id { get; init; }
        public required DateTime Time { get; init; }
        public required int Capacity { get; init; }
        public required RoomData Room { get; init; }
        public required MovieData Movie { get; init; }
    }
}

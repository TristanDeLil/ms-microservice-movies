using Howestprime.Movies.Application.Contracts.Data;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers;

    public sealed record FilteredMovieEventResponse
    {
        public required Guid Id { get; init; }
        public required RoomData Room { get; init; }
        public required DateTime Time { get; init; }
        public required Guid MovieId { get; init; }
        public required int Capacity { get; init; }
    }
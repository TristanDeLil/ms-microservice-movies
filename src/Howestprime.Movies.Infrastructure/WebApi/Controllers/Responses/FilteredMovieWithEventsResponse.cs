namespace Howestprime.Movies.Infrastructure.WebApi.Controllers;

    public sealed record FilteredMovieWithEventsResponse
    {
        public required Guid Id { get; init; }
        public required string Title { get; init; }
        public required string Genre { get; init; }
        public required string Description { get; init; }
        public required int Year { get; init; }
        public required int Duration { get; init; }
        public required string Actors { get; init; }
        public required int AgeRating { get; init; }
        public required string PosterUrl { get; init; }
        public required List<FilteredMovieEventResponse> Events { get; init; }
    }
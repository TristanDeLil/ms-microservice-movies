using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Contracts.Data
{
    public sealed record MovieData
    {
        public required Guid Id { get; init; }
        public required string Title { get; init; }
        public required string Description { get; init; }
        public required int Year { get; init; }
        public required int Duration { get; init; }
        public required string Genre { get; init; }
        public required int AgeRating { get; init; }
        public required string Actors { get; init; }
        public required string PosterUrl { get; init; }
        public required List<MovieEventData> Events { get; init; }
    }
}

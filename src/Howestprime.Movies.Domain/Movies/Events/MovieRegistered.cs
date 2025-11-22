using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Movies.Events
{
    public sealed class MovieRegistered : HowestprimeDomainEvent
    {
        public Guid MovieId { get; init; }
        public string Title { get; init; }
        public int Year { get; init; }
        public int Duration { get; init; }
        public string Genre { get; init; }
        public string Actors { get; init; }
        public int AgeRating { get; init; }
        public string PosterUrl { get; init; }

        public static MovieRegistered Create(
            Guid movieId,
            string title,
            int year,
            int duration,
            string genre,
            string actors,
            int ageRating,
            string posterUrl
            )
        {
            return new MovieRegistered(movieId, title, year, duration, genre, actors, ageRating, posterUrl);
        }

        private MovieRegistered(
            Guid movieId,
            string title,
            int year,
            int duration,
            string genre,
            string actors,
            int ageRating,
            string posterUrl) : base(nameof(MovieRegistered))
        {
            MovieId = movieId;
            Title = title;
            Year = year;
            Duration = duration;
            Genre = genre;
            Actors = actors;
            AgeRating = ageRating;
            PosterUrl = posterUrl;
        }
    }
}

using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Movies.Events
{
    public sealed class MovieDetailsChanges : HowestprimeDomainEvent
    {
        public Guid MovieId { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
        public string Poster { get; init; }
        public int Year { get; init; }
        public int Duration { get; init; }
        public string Genre { get; init; }
        public string Actors { get; init; }
        public int AgeRating { get; init; }

        public static MovieDetailsChanges Create(
            Guid movieId,
            string title,
            string description,
            int year,
            int duration,
            string genre,
            string actors,
            int ageRating,
            string poster
            )
        {
           return new MovieDetailsChanges(movieId, title,description, year, duration, genre, actors, ageRating, poster);
        }

        public MovieDetailsChanges(
            Guid movieId,
            string title,
            string description,
            int year,
            int duration,
            string genre,
            string actors,
            int ageRating,
            string poster) : base(nameof(MovieDetailsChanges))
        {
            MovieId = movieId;
            Title = title;
            Description = description;
            Poster = poster;
            Year = year;
            Duration = duration;
            Genre = genre;
            Actors = actors;
            AgeRating = ageRating;
        }
    }
}

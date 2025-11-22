using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Movies.Events;
using Howestprime.Movies.Domain.Shared;
using Microsoft.FSharp.Data.UnitSystems.SI.UnitNames;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Movies
{
    public sealed class MovieId(string? id = "") : UuidEntityId(id);
    public class Movie : Entity<MovieId>
    {
        public new MovieId Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public int Year { get; private set; }
        public int Duration { get; private set; }
        public string Genre { get; private set; }
        public string Actors { get; private set; }
        public int AgeRating { get; private set; }
        public string PosterUrl { get; private set; }

        public static Movie Create(
            MovieId id,
            string Title,
            string Description,
            int Year,
            int Duration,
            string Genre,
            string Actors,
            int AgeRating,
            string PosterUrl
            )
        {
            id ??= new MovieId();

            Movie movie = new Movie(
                id,
                Title,
                Description,
                Year,
                Duration,
                Genre,
                Actors,
                AgeRating,
                PosterUrl
            );

            //validate state  
            movie.ValidateState();
            //add domain events  
            DomainEventPublisher.Instance.Publish(
                MovieRegistered.Create
                (
                    Guid.Parse(movie.Id.Value),
                    movie.Title,
                    movie.Year,
                    movie.Duration,
                    movie.Genre,
                    movie.Actors,
                    movie.AgeRating,
                    movie.PosterUrl
                ));

            return movie;
        }

        private Movie(
            MovieId id,
            string Title,
            string Description,
            int Year,
            int Duration,
            string Genre,
            string Actors,
            int AgeRating,
            string PosterUrl
        ) : base(id)
        {
            Id = id;
            this.Title = Title;
            this.Description = Description;
            this.Year = Year;
            this.Duration = Duration;
            this.Genre = Genre;
            this.Actors = Actors;
            this.AgeRating = AgeRating;
            this.PosterUrl = PosterUrl;
        }

        public static void EnsureValidId(MovieId id)
        {
            if (id == null || string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Movie ID cannot be null or empty.");
            }
        }

        public static void EnsureValidTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Movie title cannot be null or empty.");
            }
        }

        public static void EnsureValidDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Movie description cannot be null or empty.");
            }
        }
        public static void EnsureValidYear(int year)
        {
            if (year < 1900 || year > 2050)
            {
                throw new ArgumentOutOfRangeException("Movie year is out of range.");
            }
        }

        public static void EnsureValidDuration(int duration)
        {
            if (duration <= 0)
            {
                throw new ArgumentOutOfRangeException("Movie duration must be greater than zero.");
            }
        }

        public static void EnsureValidGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                throw new ArgumentException("Movie genre cannot be null or empty.");
            }
        }

        public static void EnsureValidActors(string actors)
        {
            if (string.IsNullOrWhiteSpace(actors))
            {
                throw new ArgumentException("Movie actors cannot be null or empty.");
            }
        }

        public static void EnsureValidAgeRating(int ageRating)
        {
            if (ageRating < 0)
            {
                throw new ArgumentOutOfRangeException("Movie age rating is out of range.");
            }
        }

        public static void EnsureValidPosterUrl(string posterUrl)
        {
            if (string.IsNullOrWhiteSpace(posterUrl))
            {
                throw new ArgumentException("Movie poster URL cannot be null or empty.");
            }
        }

        public override void ValidateState()
        {
            EnsureValidId(Id);
            EnsureValidTitle(Title);
            EnsureValidDescription(Description);
            EnsureValidYear(Year);
            EnsureValidDuration(Duration);
            EnsureValidGenre(Genre);
            EnsureValidActors(Actors);
            EnsureValidAgeRating(AgeRating);
            EnsureValidPosterUrl(PosterUrl);
        }
    }
}

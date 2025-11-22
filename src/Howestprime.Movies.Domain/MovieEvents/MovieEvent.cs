using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.MovieEvents
{
    public sealed class MovieEventId(string? id = "") : UuidEntityId(id);
    public class MovieEvent : Entity<MovieEventId>
    {
        public new MovieEventId Id { get; private set; }
        public Guid MovieId { get; private set; }
        public Guid RoomId { get; private set; }
        public DateTime Time { get; private set; }
        public int Visitors { get; private set; }
        public int Capacity { get; private set; }
        public List<Booking> Bookings { get; set; }

        public static MovieEvent Create(
            MovieEventId id,
            Guid movieId,
            Guid roomId,
            DateTime time,
            int visitors,
            int capacity,
            List<Booking> bookings
        )
        {
            id ??= new MovieEventId();
            MovieEvent movieEvent = new MovieEvent(
                id,
                movieId,
                roomId,
                time,
                visitors,
                capacity,
                bookings
            );
            movieEvent.ValidateState();
            return movieEvent;
        }

        public MovieEvent()
        : base(new MovieEventId())
        {
            Bookings = new List<Booking>();
        }

        private MovieEvent(
            MovieEventId id,
            Guid movieId,
            Guid roomId,
            DateTime time,
            int visitors,
            int capacity,
            List<Booking> bookings
        ) : base(id)
        {
            Id = id;
            MovieId = movieId;
            RoomId = roomId;
            Time = time;
            Visitors = visitors;
            Capacity = capacity;
            Bookings = bookings != null ? new List<Booking>(bookings) : new List<Booking>();
        }

        public static void EnsureValidMovieEventId(MovieEventId id)
        {
            if (id == null || string.IsNullOrEmpty(id.ToString()))
            {
                throw new ArgumentException("Invalid MovieEventId");
            }
        }

        public static void EnsureValidMovieId(Guid id)
        {
            if (id == Guid.Empty || string.IsNullOrEmpty(id.ToString()))
            {
                throw new ArgumentException("Invalid MovieId");
            }
        }

        public static void EnsureValidRoomId(Guid id)
        {
            if (id == Guid.Empty || string.IsNullOrEmpty(id.ToString()))
            {
                throw new ArgumentException("Invalid RoomId");
            }
        }

        public static void EnsureValidTime(DateTime time)
        {
            if (time == default)
            {
                throw new ArgumentException("Invalid Time");
            }
            //time must be between 15-19h
            if (time.Hour < 15 || time.Hour > 19)
            {
                throw new ArgumentException("Invalid Time");
            }
        }

        public static void EnsureValidVisitors(int visitors)
        {
            if (visitors < 0)
            {
                throw new ArgumentException("Invalid Visitors");
            }
        }

        public static void EnsureValidCapacity(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException("Invalid Capacity");
            }
        }

        public static void EnsureValidBookings(List<Booking> bookings)
        {
            if (bookings == null || bookings.Count < 0)
            {
                throw new ArgumentException("Invalid Bookings");
            }
        }

        public override void ValidateState()
        {
            EnsureValidMovieEventId(Id);
            EnsureValidMovieId(MovieId);
            EnsureValidRoomId(RoomId);
            EnsureValidTime(Time);
            //EnsureValidVisitors(Visitors);
            EnsureValidCapacity(Capacity);
            //EnsureValidBookings(Bookings);
        }
    }
}

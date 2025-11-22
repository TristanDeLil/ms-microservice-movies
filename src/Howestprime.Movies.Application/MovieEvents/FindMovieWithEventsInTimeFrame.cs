using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Data.Filters;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.MovieEvents;

public sealed record FindMovieWithEventsInTimeFrameInput(
    string Title,
    string Genre
);
public class FindMovieWithEventsInTimeFrame(
    IAllMovieEventsQuery allMoviesWithEventsQuery,
    IMovieByIdQuery findMovieByIdQuery,
    IRoomByIdQuery findRoomByIdQuery) 
    :IUseCase<FindMovieWithEventsInTimeFrameInput, Task<IReadOnlyList<MovieEventData>>>
{
    private readonly IAllMovieEventsQuery _allMoviesWithEventsQuery = allMoviesWithEventsQuery;
    private readonly IMovieByIdQuery _findMovieByIdQuery = findMovieByIdQuery;
    private readonly IRoomByIdQuery _findRoomByIdQuery = findRoomByIdQuery;
    public async Task<IReadOnlyList<MovieEventData>> Execute(FindMovieWithEventsInTimeFrameInput input)
    {
        IReadOnlyList<MovieEventData> events;
        //fetch all movie events within 14 days
        if (string.IsNullOrWhiteSpace(input.Title) && string.IsNullOrWhiteSpace(input.Genre))
        {
            events = await _allMoviesWithEventsQuery.Fetch(MovieEventDataExpression.EventInNext14Days());
        }
        //TODO finish FR07
        events = await _allMoviesWithEventsQuery.Fetch(
            MovieEventDataExpression.TitleOrGenreAndEventInNext14Days(input.Title, input.Genre)
        );
        //fetch the movie linked to the event
        List<Guid> movieIds = events.Select(x => x.MovieId).Distinct().ToList();
        Dictionary<Guid, MovieData> movies = new Dictionary<Guid, MovieData>();
        foreach (Guid movieId in movieIds)
        {
            MovieData? movie = await _findMovieByIdQuery.Fetch(new MovieId(movieId.ToString()));
            if (movie != null)
            {
                movies[movieId] = movie;
            }
        }

        List<Guid> roomIds = events.Select(x => x.RoomId).Distinct().ToList();
        Dictionary<Guid, RoomData> rooms = new Dictionary<Guid, RoomData>();
        foreach (Guid roomId in roomIds)
        {
            RoomData? room = await _findRoomByIdQuery.Fetch(new RoomId(roomId.ToString()));
            if (room != null)
            {
                rooms[roomId] = room;
            }
        }


        return events.Select(x => new MovieEventData
        {
            Id = x.Id,
            Time = x.Time,
            RoomId = x.RoomId,
            MovieId = x.MovieId,
            Capacity = x.Capacity,
            Room = rooms.ContainsKey(x.RoomId) ? rooms[x.RoomId] : null,
            Movie = movies.ContainsKey(x.MovieId) ? movies[x.MovieId] : null
        }).ToList();
    }
}

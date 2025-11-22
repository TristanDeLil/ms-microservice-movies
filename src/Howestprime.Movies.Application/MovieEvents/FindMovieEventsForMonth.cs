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

public sealed record FindMovieEventsForMonthInput(
    int month,
    int year
);
public sealed class FindMovieEventsForMonth(
    IAllMovieEventsQuery findMovieEventsForMonthQuery,
    IMovieByIdQuery findMovieByIdQuery,
    IRoomByIdQuery findRoomByIdQuery
    ) : IUseCase<FindMovieEventsForMonthInput, Task<IReadOnlyList<MovieEventData>>>
{
    private readonly IAllMovieEventsQuery _findMovieEventsForMonthQuery = findMovieEventsForMonthQuery;
    private readonly IMovieByIdQuery _findMovieByIdQuery = findMovieByIdQuery;
    private readonly IRoomByIdQuery _findRoomByIdQuery = findRoomByIdQuery;
    public async Task<IReadOnlyList<MovieEventData>> Execute(FindMovieEventsForMonthInput input)
    {
        // Fetch all movie events for the month
        List<MovieEventData> movieEvents = (await _findMovieEventsForMonthQuery.Fetch(
            MovieEventDataExpression.MovieEventForSameMonth(input.month, input.year)
        )).ToList();

        //fetch all unique movie and room IDs
        List<Guid> movieIds = movieEvents.Select(x => x.MovieId).Distinct().ToList();
        List<Guid> roomIds = movieEvents.Select(x => x.RoomId).Distinct().ToList();

        //fetch all movies
        Dictionary<Guid, MovieData> movies = new Dictionary<Guid, MovieData>();
        foreach (Guid id in movieIds)
        {
            MovieData? movie = await _findMovieByIdQuery.Fetch(new MovieId(id.ToString()));
            if (movie != null)
            {
                movies[id] = movie;
            }
        }

        //fetch all rooms
        Dictionary<Guid, RoomData> rooms = new Dictionary<Guid, RoomData>();
        foreach (Guid id in roomIds)
        {
            RoomData? room = await _findRoomByIdQuery.Fetch(new RoomId(id.ToString()));
            if (room != null)
            {
                rooms[id] = room;
            }
        }
        //map each event to its correct movie and room
        return movieEvents.Select(x => new MovieEventData
        {
            Id = x.Id,
            Time = x.Time,
            RoomId = x.RoomId,
            MovieId = x.MovieId,
            Capacity = x.Capacity,
            Room = rooms.TryGetValue(x.RoomId, out var room) ? room : null!,
            Movie = movies.TryGetValue(x.MovieId, out var movie) ? movie : null!
        }).ToList();
    }
}

using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.Movies;
using System.Linq.Expressions;

namespace Howestprime.Movies.Application.Contracts.Ports;

public interface IAllMoviesQuery
{
    Task<IReadOnlyList<MovieData>> Fetch(Expression<Func<MovieData, bool>> filter);
}

public interface IAllMovieEventsQuery
{
    Task<IReadOnlyList<MovieEventData>> Fetch(Expression<Func<MovieEventData, bool>> filter);
}
public interface IFindMovieByIdWithEventsQuery
{
    Task<IReadOnlyList<MovieEventData>> Fetch(MovieId id);
}
public interface IMovieByIdQuery
{
    Task<MovieData?> Fetch(MovieId id);
}

public interface IRoomByIdQuery
{
    Task<RoomData?> Fetch(RoomId id);
}
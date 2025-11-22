using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.MovieEvents;

public interface IMovieEventRepository : IRepository<MovieEvent, MovieEventId>
{
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers.Responses
{
    public sealed record AllMovieEvents
    (
        IEnumerable<MovieEventResponse> Data
    );
}

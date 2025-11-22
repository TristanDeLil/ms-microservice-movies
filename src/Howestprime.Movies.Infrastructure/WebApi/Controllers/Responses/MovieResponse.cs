using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers.Responses;

public sealed record MovieResponse(
    Guid Id,
    string Title,
    string description,
    int Year,
    int Duration,
    string Genre,
    string Actors,
    int AgeRating,
    string PosterUrl
);


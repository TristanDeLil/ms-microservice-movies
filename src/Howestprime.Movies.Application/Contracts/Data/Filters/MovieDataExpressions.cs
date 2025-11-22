using Microsoft.FSharp.Data.UnitSystems.SI.UnitNames;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Contracts.Data.Filters;

public static class MovieDataExpressions
{
    public static Expression<Func<MovieData, bool>> TitleContainsAndGenreEquals(string? title, string? genre)
    {
        return movie => movie.Title.ToLower().Contains(title.ToLower()) ||
               movie.Genre.ToLower().Equals(genre.ToLower());
    }
}

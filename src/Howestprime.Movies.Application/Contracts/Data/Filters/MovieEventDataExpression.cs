using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Contracts.Data.Filters;

public static class MovieEventDataExpression
{
    //check if the movie for the same month
    public static Expression<Func<MovieEventData, bool>> MovieEventForSameMonth(int month, int year)
    {
        return movieEvent => movieEvent.Time.Month == month && movieEvent.Time.Year == year;
    }

    public static Expression<Func<MovieEventData, bool>> TitleContainsAndGenreEquals(string? title, string? genre)
    {
        return movieEvent => movieEvent.Movie.Title.ToLower().Contains(title.ToLower()) ||
                             movieEvent.Movie.Genre.ToLower().Equals(genre.ToLower());
    }

    //check if event is in the next 14 days
    public static Expression<Func<MovieEventData, bool>> EventInNext14Days()
    {
        DateTime today = DateTime.UtcNow.Date;
        DateTime end = today.AddDays(14);
        return movieEvent => movieEvent.Time >= today && movieEvent.Time <= end;
    }

    public static Expression<Func<MovieEventData, bool>> TitleOrGenreAndEventInNext14Days(string? title, string? genre)
    {
        DateTime today = DateTime.UtcNow.Date;
        DateTime end = today.AddDays(14);

        return movieEvent =>
            (movieEvent.Movie.Title.ToLower().Contains(title.ToLower()) ||
             movieEvent.Movie.Genre.ToLower().Equals(genre.ToLower())) &&
            movieEvent.Time >= today && movieEvent.Time <= end;
    }
}

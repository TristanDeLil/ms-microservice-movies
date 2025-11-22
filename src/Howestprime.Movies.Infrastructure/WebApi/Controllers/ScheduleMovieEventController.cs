using Domaincrafters.Application;
using Howestprime.Movies.Application.MovieEvents;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Howestprime.Movies.Infrastructure.WebApi.Controllers.RegisterMovieController;

namespace Howestprime.Movies.Infrastructure.WebApi.Controllers;

public sealed class ScheduleMovieEventController
{
    public static async Task<Results<Created<string>, BadRequest>> Invoke(
     [FromBody] ScheduleMovieEventBody body,
     [FromServices] IUseCase<ScheduleMovieEventInput, Task<string>> scheduleMovieEvent
 )
    {
        ScheduleMovieEventInput input = new ScheduleMovieEventInput(
                body.MovieId,
                body.Time,
                body.ScheduledDate,
                body.RoomId
            );
        try
        {
            string movieEventId = await scheduleMovieEvent.Execute(input);
            return TypedResults.Created($"/api/movie-events/{movieEventId}", movieEventId);
        }
        catch (Exception E)
        {
            Console.WriteLine(E.Message);
            return TypedResults.BadRequest();
        }
    }
    public sealed record ScheduleMovieEventBody
    {
        [Required]
        public required Guid MovieId { get; init; }
        [Required]
        public required TimeOnly Time { get; init; }
        [Required]
        public required DateOnly ScheduledDate { get; init; }
        [Required]
        public required Guid RoomId { get; init; }
    }
}

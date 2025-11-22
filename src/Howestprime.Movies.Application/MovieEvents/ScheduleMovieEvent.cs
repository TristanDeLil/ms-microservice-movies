using Aornis;
using Domaincrafters.Application;
using Howestprime.Movies.Domain.Bookings;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Movies;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.MovieEvents;

public sealed record ScheduleMovieEventInput(
   Guid MovieId,
   TimeOnly Time,
   DateOnly ScheduledDate,
   Guid RoomId
);
public sealed class ScheduleMovieEvent(
    IMovieEventRepository movieEventRepository,
    IMovieRepository movieRepository,
    IRoomRepository roomRepository,
    IUnitOfWork unitOfWork,
    ILogger<ScheduleMovieEvent> logger
    ) : IUseCase<ScheduleMovieEventInput, Task<string>>
{
    private readonly IMovieEventRepository _movieEventRepository = movieEventRepository;
    private readonly IMovieRepository _movieRepository = movieRepository;
    private readonly IRoomRepository _roomRepository = roomRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<ScheduleMovieEvent> _logger = logger;
    public async Task<string> Execute(ScheduleMovieEventInput input)
    {
        Console.WriteLine("schedule a movie event");
        // Fix for CS1503: Convert the Guid to a MovieId before passing it to the repository method.  
        Movie movie = (await _movieRepository.ById(new MovieId(input.MovieId.ToString())))
            .OrElseThrow(() => new ArgumentException($"User with id {input.MovieId} not found"));

        // Check if the room exists  
        Room room = (await _roomRepository.ById(new RoomId(input.RoomId.ToString())))
            .OrElseThrow(() => new ArgumentException($"room with {input.RoomId} not found"));

        // Scheduled date should be in the future  
        if (input.ScheduledDate < DateOnly.FromDateTime(DateTime.Now))
        {
            _logger.LogError("Scheduled date {scheduledDate} is in the past", input.ScheduledDate);
            throw new Exception($"Scheduled date {input.ScheduledDate} is in the past.");
        }

        // Check if the time is valid (15h - 19h)  
        if (input.Time.Hour < 15 || input.Time.Hour > 19)
        {
            _logger.LogError("Time {time} is not valid. Time should be between 15h and 19h", input.Time);
            throw new Exception($"Time {input.Time} is not valid. Time should be between 15h and 19h.");
        }

        // Combine time and scheduled date to datetime  
        DateTime scheduledDateTime = new DateTime(input.ScheduledDate.Year, input.ScheduledDate.Month, input.ScheduledDate.Day, input.Time.Hour, input.Time.Minute, 0);
        // Replace the problematic line with the following:
        MovieEvent movieEvent = MovieEvent.Create(
            new MovieEventId(),
            input.MovieId,
            input.RoomId,
            scheduledDateTime,
            0,
            room.Capacity,
            new List<Booking>()
        );

        try
        {
            await _movieEventRepository.Save(movieEvent);

            await _unitOfWork.Do();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error saving movie event");
            throw;
        }


        _logger.LogInformation("MovieEvent {movieEventId} registered", movieEvent.Id);

        return movieEvent.Id.ToString();
    }
}

using Domaincrafters.Application;
using Domaincrafters.Domain;
using Howestprime.Movies.Domain.Bookings;
using Howestprime.Movies.Domain.Bookings.Enums;
using Howestprime.Movies.Domain.MovieEvents;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.MovieEvents;

public sealed record BookMovieEventInput(
    Guid movieEventID,
    int standardVistors,
    int discountVisitors
);
public class BookMovieEvent(IMovieEventRepository movieEventRepository, IUnitOfWork unitOfWork)
  : IUseCase<BookMovieEventInput, Task<string>>
{
    private readonly IMovieEventRepository _movieEventRepository = movieEventRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<string> Execute(BookMovieEventInput input)
    {
        MovieEvent movieEvent = (await _movieEventRepository.ById(new MovieEventId(input.movieEventID.ToString())))
            .OrElseThrow(() => new ArgumentException($"Movie event with id {input.movieEventID} not found"));

        Booking booking = Booking.Create(
            new BookingId(),
            movieEvent.Id,
            BookingStatus.Open,
            PaymentStatus.Pending,
            input.standardVistors,
            input.discountVisitors,
            new List<string> { "1", "2", "3" }
        );

        if (movieEvent.Bookings == null)
        {
            Console.WriteLine("Bookings list is null, initializing it.");
            movieEvent.Bookings = new List<Booking>();
        }
        // Add the new booking to the list
        List<Booking> bookings = movieEvent.Bookings;
        bookings.Add(booking);

        //visitors cannot exceed capacity, throw exception if it does
        if (movieEvent.Visitors + input.standardVistors + input.discountVisitors > movieEvent.Capacity)
        {
            throw new InvalidOperationException("Cannot book movie event: total visitors exceed capacity.");
        }
        
        MovieEvent updatedMovieEvent = MovieEvent.Create(
            movieEvent.Id,
            movieEvent.MovieId,
            movieEvent.RoomId,
            movieEvent.Time,
            movieEvent.Visitors + input.standardVistors + input.discountVisitors, // Update the visitors count  
            movieEvent.Capacity,
            bookings
        );
        
        try
        {
            await _movieEventRepository.Remove(movieEvent);
            await _unitOfWork.Do();
            await _movieEventRepository.Save(updatedMovieEvent);
            await _unitOfWork.Do();
            //trigger event bookingOpened to message broker
            DomainEventPublisher.Instance.Publish(
                Domain.Bookings.Events.BookingOpened.Create(
                    Guid.Parse(booking.Id.Value),
                    Guid.Parse(booking.MovieEventId.Value),
                    updatedMovieEvent.RoomId.ToString(),
                    booking.StandardVisitors,
                    booking.DiscountVisitors,
                    booking.SeatNumbers
                )
            );

        }
        catch (Exception ex)
        {
            // Log the error  
            Console.WriteLine($"Error while booking movie event: {ex.Message}");
            throw new Exception("An error occurred while booking the movie event. Please try again later.");
        }

        // Return the booking ID  
        return booking.Id.ToString();
    }
}

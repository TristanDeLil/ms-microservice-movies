using Domaincrafters.Application;
using Howestprime.Movies.Domain.Bookings.Enums;
using Howestprime.Movies.Domain.MovieEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.MovieEvents;

public sealed record CloseBookingInput(
   Guid BookingID,
   PaymentStatus CloseBookingReason
);

public class CloseBooking(IMovieEventRepository movieEventRepository, IUnitOfWork unitOfWork)
   : IUseCase<CloseBookingInput, Task<string>>  
{
    private readonly IMovieEventRepository _movieEventRepository = movieEventRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<string> Execute(CloseBookingInput input)
    {
        //MovieEvent movieEvent = (await _movieEventRepository.ByBookingId)


        return null;
    }
}
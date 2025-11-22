using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Data;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Application.MovieEvents;
using Howestprime.Movies.Application.Movies;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Movies;
using Microsoft.Extensions.DependencyInjection;

namespace Howestprime.Movies.Main.Modules;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        return services.AddRegisterMovie()
            .AddFindMoviesByFilters()
            .AddFindMovieById()
            .AddScheduleMovieEvent()
            .AddFindMovieByIdWithEvents()
            .AddFindMovieEventsForMonth()
            .AddFindMovieWithEventsInTimeFrame()
            .AddBookMovieEvent()
            .AddChangeMovieDetails();
    }

    public static IServiceCollection AddChangeMovieDetails(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<ChangeMovieDetailsInput, Task<string>>>(serviceProvider =>
            {
                var movieRepository = serviceProvider.GetRequiredService<IMovieRepository>();
                var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();
                return new ChangeMovieDetails(movieRepository, unitOfWork);
            });
    }
    public static IServiceCollection AddBookMovieEvent(this IServiceCollection services)
    {
        return services.AddScoped<IUseCase<BookMovieEventInput, Task<string>>>(ServiceProvider =>
        {
            var movieEventRepository = ServiceProvider.GetRequiredService<IMovieEventRepository>();
            var unitOfWork = ServiceProvider.GetRequiredService<IUnitOfWork>();
            return new BookMovieEvent(movieEventRepository,unitOfWork);
        });
    }
    public static IServiceCollection AddFindMovieWithEventsInTimeFrame(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<FindMovieWithEventsInTimeFrameInput, Task<IReadOnlyList<MovieEventData>>>>(serviceProvider =>
            {
                var allMoviesWithEventsQuery = serviceProvider.GetRequiredService<IAllMovieEventsQuery>();
                var findMovieByIdQuery = serviceProvider.GetRequiredService<IMovieByIdQuery>();
                var findRoomByIdQuery = serviceProvider.GetRequiredService<IRoomByIdQuery>();
                return new FindMovieWithEventsInTimeFrame(allMoviesWithEventsQuery,findMovieByIdQuery,findRoomByIdQuery);
            });
    }

    private static IServiceCollection AddFindMovieEventsForMonth(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<FindMovieEventsForMonthInput, Task<IReadOnlyList<MovieEventData>>>>(serviceProvider =>
            {
                var findMovieEventsForMonthQuery = serviceProvider.GetRequiredService<IAllMovieEventsQuery>();
                var findMovieByIdQuery = serviceProvider.GetRequiredService<IMovieByIdQuery>();
                var findRoomByIdQuery = serviceProvider.GetRequiredService<IRoomByIdQuery>();
                return new FindMovieEventsForMonth(findMovieEventsForMonthQuery,findMovieByIdQuery,findRoomByIdQuery);
            });
    }
    private static IServiceCollection AddFindMovieByIdWithEvents(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<FindMovieByIdWithEventsInput, Task<MovieData>>>(serviceProvider =>
            {
                var findMovieByIdQuery = serviceProvider.GetRequiredService<IMovieByIdQuery>();
                var findMovieByIdWithEventsQuery = serviceProvider.GetRequiredService<IFindMovieByIdWithEventsQuery>();
                var movieRepository = serviceProvider.GetRequiredService<IMovieRepository>();
                return new FindMovieByIdWithEvents(findMovieByIdWithEventsQuery, movieRepository);
            });
    }
    private static IServiceCollection AddScheduleMovieEvent(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<ScheduleMovieEventInput, Task<string>>>(serviceProvider =>
            {
                var movieEventRepository = serviceProvider.GetRequiredService<IMovieEventRepository>();
                var movieRepository = serviceProvider.GetRequiredService<IMovieRepository>();
                var roomRepository = serviceProvider.GetRequiredService<IRoomRepository>();
                var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();
                var logger = serviceProvider.GetRequiredService<ILogger<ScheduleMovieEvent>>();
                return new ScheduleMovieEvent(movieEventRepository, movieRepository, roomRepository, unitOfWork, logger);
            });
    }
    private static IServiceCollection AddFindMovieById(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<FindMovieByIdInput, Task<MovieData?>>>(serviceProvider =>
            {
                var findMovieByIdQuery = serviceProvider.GetRequiredService<IMovieByIdQuery>();
                return new FindMovieById(findMovieByIdQuery);
            });
    }
    private static IServiceCollection AddRegisterMovie(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<RegisterMovieInput, Task<string>>>(serviceProvider =>
            {
                var movieRepository = serviceProvider.GetRequiredService<IMovieRepository>();
                var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();
                var logger = serviceProvider.GetRequiredService<ILogger<RegisterMovie>>();
                return new RegisterMovie(movieRepository, unitOfWork, logger);
            });
    }

    private static IServiceCollection AddFindMoviesByFilters(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<FindMoviesByFiltersInput, Task<IReadOnlyList<MovieData>>>>(serviceProvider =>
            {
                var AllMoviesQuery = serviceProvider.GetRequiredService<IAllMoviesQuery>();
                return new FindMoviesByFilters(AllMoviesQuery);
            });
    }
}
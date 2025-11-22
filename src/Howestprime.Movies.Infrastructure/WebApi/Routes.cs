using Howestprime.Movies.Infrastructure.WebApi.Controllers;
using Howestprime.Movies.Infrastructure.WebApi.Shared.Validators;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using System.Net.Mime;
using static Howestprime.Movies.Infrastructure.WebApi.Controllers.ChangeMovieDetailsController;
using static Howestprime.Movies.Infrastructure.WebApi.Controllers.FindMovieByIdController;
using static Howestprime.Movies.Infrastructure.WebApi.Controllers.FindMoviesByFiltersController;
using static Howestprime.Movies.Infrastructure.WebApi.Controllers.RegisterMovieController;
using static Howestprime.Movies.Infrastructure.WebApi.Controllers.ScheduleMovieEventController;

namespace Howestprime.Movies.Infrastructure.WebApi;

public static class Routes
{
    public static OpenApiInfo OpenApiInfo { get; } = new OpenApiInfo
    {
        Version = "v1",
        Title = "Movies API",
        Description = "A simple API to manage movies and movie events.",
        Contact = new OpenApiContact
        {
            Name = "Tristan De Lil",
            Email = "tristan.de.lil@student.howest.be"
        }
    };

    public static WebApplication MapRoutes(this WebApplication app)
    {
        MapMoviesRoutes(app);
        MapMoviesEventsRoutes(app);
        return app;
    }
    private static void MapMoviesEventsRoutes(this WebApplication app)
    {
        app.MapPost("/api/movie-events", ScheduleMovieEventController.Invoke)
            .WithName("Schedule Movie Event")
            .WithDescription("Schedule a new movie event by associating a registered movie with a time slot, room, and future date")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<ScheduleMovieEventBody>>()
            .WithOpenApi();

        app.MapGet("/api/movie-events/monthly", FindMovieEventsForMonthController.Invoke)
            .WithName("Find Movie Events By Month")
            .WithDescription("Find all movie events for a specific month")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();

        app.MapGet("/api/movie-events", FindMovieWithEventsInTimeFrameController.Invoke)
            .WithName("Find Movie Events In Time Frame")
            .WithDescription("Find all movie events in a specific time frame")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<AllMovieEventsParameters>>()
            .WithOpenApi();
       
        app.MapPost("/api/movie-events/{movieEventId}/bookings",BookMovieEventController.Invoke)
            .WithName("Book Movie Event")
            .WithDescription("Book a movie event by its ID")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<BookMovieEventBody>>()
            .WithOpenApi();
    }
    private static void MapMoviesRoutes(this WebApplication app)
    {
        app.MapPost("/api/movies", RegisterMovieController.Invoke)
            .WithName("RegisterMovie")
            .WithDescription("Register a new movie")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<RegisterMovieBody>>()
            .WithOpenApi();

        app.MapGet("/api/movies/{id}", FindMovieByIdController.Invoke)
            .WithName("FindMovieById")
            .WithDescription("Find a movie by id")
            .WithOpenApi();

        app.MapGet("/api/movies", FindMoviesByFiltersController.Invoke)
            .WithName("FindMoviesByFilters")
            .WithDescription("Find movies by filters")
            .WithOpenApi();

        app.MapGet("/api/movies/{id}/events", FindMovieByIdWithEventsController.Invoke)
           .WithName("FindMovieByIdWithEvents")
           .WithDescription("Find a movie by id with events")
           .WithOpenApi();

        app.MapPut("/api/movies/{movieId}", ChangeMovieDetailsController.Invoke)
            .WithName("ChangeMovieDetails")
            .WithDescription("Change the details of a movie by id")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<ChangeMovieDetailsBody>>()
            .WithOpenApi();
    }
}

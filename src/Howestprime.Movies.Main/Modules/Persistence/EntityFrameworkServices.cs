using Domaincrafters.Application;
using Howestprime.Movies.Application.Contracts.Ports;
using Howestprime.Movies.Domain.Facilities;
using Howestprime.Movies.Domain.MovieEvents;
using Howestprime.Movies.Domain.Movies;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Configurations;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Queries;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.Repositories;
using Howestprime.Movies.Infrastructure.Persistence.EntityFramework.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Howestprime.Movies.Main.Modules.Persistence;

public static class EntityFrameworkServices
{
    public static IServiceCollection AddEntityFrameworkServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddDbContext(configuration)
            .AddRepositories()
            .AddQueries()
            .AddScoped<IUnitOfWork, EntityFrameworkUoW>();

        return services;
    }
    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string databaseProvider = configuration.GetValue<string>("Database:Provider")!;
        switch (databaseProvider)
        {
            case "PostgreSQL":
                services.AddDbContext<DomainContextBase, DomainContextPostgres>();
                services.AddDbContext<QueryContextBase, QueryContextPostgres>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }

    private static IServiceCollection AddRepositories(
        this IServiceCollection services
    )
    {
        return services
            .AddScoped<IMovieRepository, MovieRepository>()
            .AddScoped<IMovieEventRepository,MovieEventRepository>()
            .AddScoped<IRoomRepository,RoomRepository>();
    }

    private static IServiceCollection AddQueries(
        this IServiceCollection services
    )
    {
        return services.AddScoped<IAllMoviesQuery, AllMoviesQuery>()
            .AddScoped<IMovieByIdQuery, MovieByIdQuery>()
            .AddScoped<IFindMovieByIdWithEventsQuery, FindMovieByIdWithEventsQuery>()
            .AddScoped<IAllMovieEventsQuery,AllMovieEventsQuery>()
            .AddScoped<IRoomByIdQuery, RoomByIdQuery>();
    }
    
    public static WebApplication ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DomainContextBase>();

        context.Database.Migrate();
        Console.WriteLine("Database migrated.");

        return app;
    }
}
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MasterNet.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration

    )
    {
        services.AddDbContext<MasteNetDbContext> (options => { 

            options.LogTo(Console.WriteLine,new []
            {
                DbLoggerCategory.Database.Command.Name
                
            },LogLevel.Information).EnableSensitiveDataLogging();
         options
         .UseSqlite(configuration.GetConnectionString("SqliteDatabase"))
         .UseAsyncSeeding(async(context,status,cancellationToken) =>
        {

            var masternetDbContext = (MasteNetDbContext)context;
            var logger = context.GetService<ILogger<MasteNetDbContext>>()  ;
            try
            {
                await SeedDatabase.SeedRolesAndUsersAsync(masternetDbContext,logger,cancellationToken);
                await SeedDatabase.SeedPreciosAsync(masternetDbContext, logger, cancellationToken);
                await SeedDatabase.SeedInstructoresAsync(masternetDbContext, logger, cancellationToken);
                await SeedDatabase.SeedCalificacionesAsync(masternetDbContext, logger, cancellationToken);
                await SeedDatabase.SeedCursosAsync(masternetDbContext, logger, cancellationToken);

            }
            catch(Exception ex)
          {
            Console.WriteLine($"Error during seeding: {ex.Message}");
          }
        });
    });


        return services;
        

    }

}

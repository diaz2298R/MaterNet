using System;
using Microsoft.Extensions.DependencyInjection;

namespace MasterNet.Application;

public static class DependencyInjection
{

    public static IServiceCollection addAplication(
        this IServiceCollection services
    )
    {
        services.AddMediatR( configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

        });

        return services;
        
    }

}
